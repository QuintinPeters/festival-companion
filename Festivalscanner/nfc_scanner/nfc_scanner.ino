#include <SPI.h>
#include <MFRC522.h>
#include <WiFi.h>
#include <HTTPClient.h>
#include "secrets.h"

#define SS_PIN 21
#define RST_PIN 22
#define SUCCESS_LED_PIN 4
#define ERROR_LED_PIN 17
#define BUZZER_PIN 16

#define WIFI_TIMEOUT_MS 20000

MFRC522 mfrc522(SS_PIN, RST_PIN);
bool systemOk = false;

// Premade sound functions
void beepOnce(int freq, int ms) {
  tone(BUZZER_PIN, freq);
  delay(ms);
  noTone(BUZZER_PIN);
}

void errorSound() {
  beepOnce(500, 300);
  delay(100);
  beepOnce(400, 500);
}

void error() {
  digitalWrite(ERROR_LED_PIN, HIGH);
  beepOnce(500, 300);
  delay(100);
  beepOnce(400, 500);
  digitalWrite(ERROR_LED_PIN, LOW);
}

String uidToString() {
  String s = "";
  for (byte i = 0; i < mfrc522.uid.size; i++) {
    if (mfrc522.uid.uidByte[i] < 0x10) s += "0";
    s += String(mfrc522.uid.uidByte[i], HEX);
  }
  s.toUpperCase();  
  return s;
}

// Returns 1 = linked, 0 = not linked, -1 = server/network error
int checkCard(const String& uid) {
  if (WiFi.status() != WL_CONNECTED) return -1;

  HTTPClient http;
  http.begin(SERVER_URL);
  http.setTimeout(10000);
  http.addHeader("Content-Type", "application/json");
  http.addHeader("x-api-key", API_KEY);
  int code = http.POST("{\"uid\":\"" + uid + "\"}");
  http.end();

  Serial.printf("Server replied: %d\n", code);

  if (code == 200) return 1;
  if (code == 404) return 0;
  return -1;
}

void setup() {
  Serial.begin(115200);
  delay(200);

  
  pinMode(SUCCESS_LED_PIN, OUTPUT);
  pinMode(ERROR_LED_PIN, OUTPUT);
  pinMode(BUZZER_PIN, OUTPUT);

  digitalWrite(ERROR_LED_PIN, LOW);

  Serial.printf("\nConnecting to %s...\n", WIFI_SSID);
  WiFi.mode(WIFI_STA);
  WiFi.begin(WIFI_SSID, WIFI_PASS);

  unsigned long start = millis();

  while (WiFi.status() != WL_CONNECTED && millis() - start < WIFI_TIMEOUT_MS) {
    delay(500);
    Serial.print(".");
    //Serial.printf(" [status %d]", WiFi.status());
  }

  if (WiFi.status() != WL_CONNECTED) {
    Serial.println("\nERROR: Wi-Fi connection failed!");
    digitalWrite(ERROR_LED_PIN, HIGH);
    errorSound();
    return;
  }

  Serial.println("\nConnected to Wi-Fi!");
  Serial.print("IP address: ");
  Serial.println(WiFi.localIP());

  pinMode(SS_PIN, OUTPUT);
  SPI.begin(18, 19, 23, SS_PIN);
  mfrc522.PCD_Init();
  mfrc522.PCD_DumpVersionToSerial();

  byte version = mfrc522.PCD_ReadRegister(MFRC522::VersionReg);
  if (version == 0x00 || version == 0xFF) {
    Serial.println("ERROR: RC522 not detected, check wiring!");
    digitalWrite(ERROR_LED_PIN, HIGH);
    errorSound();
    return;
  }

  systemOk = true;
  beepOnce(2000, 300);
}

void loop() {
  if (!systemOk) return;

  if (!mfrc522.PICC_IsNewCardPresent()) return;

  if (!mfrc522.PICC_ReadCardSerial()) {
    Serial.println("ERROR: card scan failed, try again");
    digitalWrite(ERROR_LED_PIN, HIGH);
    errorSound();
    digitalWrite(ERROR_LED_PIN, LOW);
    return;
  }

  String uid = uidToString();
  Serial.println("Card UID: " + uid);

  int result = checkCard(uid);

  if (result == 1) {
    Serial.println("Chip is linked to an account");
    digitalWrite(SUCCESS_LED_PIN, HIGH);
    for (int i = 0; i < 3; i++) {
      beepOnce(3500, 100);
      delay(50);
    }
    digitalWrite(SUCCESS_LED_PIN, LOW);
  } else {
    Serial.println(result == 0 ? "Chip NOT linked" : "Server/network error");
    // digitalWrite(ERROR_LED_PIN, HIGH);
    // errorSound();
    // digitalWrite(ERROR_LED_PIN, LOW);
    error();
  }

  mfrc522.PICC_HaltA();
}