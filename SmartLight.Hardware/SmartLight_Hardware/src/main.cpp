#include <Arduino.h>
#include <WiFi.h>
#include <WebServer.h>

const char* ssid = "Wokwi-GUEST";
const char* password = "";

WebServer server(80);

const int ledPin = 2;       // Пін, до якого підключено LED
const int pwmChannel = 0;   // Канал ШІМ
const int pwmFreq = 5000;   // Частота ШІМ 5 кГц
const int pwmResolution = 8;// Роздільна здатність 8 біт (0-255)

int currentPWM = 0;

void setup() {
  Serial.begin(115200);

  // 1. Налаштування ШІМ (PWM)
  ledcSetup(pwmChannel, pwmFreq, pwmResolution);
  ledcAttachPin(ledPin, pwmChannel);
  ledcWrite(pwmChannel, currentPWM);

  // 2. Підключення до Wi-Fi
  WiFi.begin(ssid, password);
  Serial.print("Connecting to WiFi");
  while (WiFi.status() != WL_CONNECTED) {
    delay(500);
    Serial.print(".");
  }
  Serial.println("\nConnected! IP address: ");
  Serial.println(WiFi.localIP());

  // 3. Ендпоінт: Отримати поточну яскравість
  server.on("/api/getBrightness", HTTP_GET, []() {
    server.sendHeader("Access-Control-Allow-Origin", "*");
    String json = "{\"brightness\":" + String(currentPWM) + "}";
    server.send(200, "application/json", json);
  });

  // 4. Ендпоінт: Встановити нову яскравість
  server.on("/api/setBrightness", HTTP_GET, []() {
    server.sendHeader("Access-Control-Allow-Origin", "*");
    
    if (server.hasArg("value")) {
      currentPWM = server.arg("value").toInt();
      
      currentPWM = constrain(currentPWM, 0, 255); 

      ledcWrite(pwmChannel, currentPWM);

      String json = "{\"status\":\"success\", \"brightness\":" + String(currentPWM) + "}";
      server.send(200, "application/json", json);
    } else {
      server.send(400, "application/json", "{\"error\":\"Missing 'value' parameter\"}");
    }
  });

  // Обробка CORS для запитів з браузера
  server.onNotFound([]() {
    if (server.method() == HTTP_OPTIONS) {
      server.sendHeader("Access-Control-Allow-Origin", "*");
      server.sendHeader("Access-Control-Allow-Methods", "GET, POST, OPTIONS");
      server.sendHeader("Access-Control-Allow-Headers", "Content-Type");
      server.send(204);
    } else {
      server.send(404, "text/plain", "Not found");
    }
  });

  server.begin();
  Serial.println("HTTP server started");
}

void loop() {
  server.handleClient();
  delay(2);
}