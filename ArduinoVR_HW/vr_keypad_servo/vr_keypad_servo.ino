#include "Adafruit_Keypad.h"
#include <Servo.h>

// 4x4 矩陣按鈕設定 (D9~D6 為列, D5~D2 為欄)
const byte ROWS = 4;
const byte COLS = 4;
char keys[ROWS][COLS] = {
  {'1','2','3','A'},
  {'4','5','6','B'},
  {'7','8','9','C'},
  {'*','0','#','D'}
};
byte rowPins[ROWS] = {9, 8, 7, 6};
byte colPins[COLS] = {5, 4, 3, 2};

Adafruit_Keypad customKeypad = Adafruit_Keypad(makeKeymap(keys), rowPins, colPins, ROWS, COLS);

// SG-90 伺服馬達設定
const int SERVO_PIN = 10;
Servo myServo;

String inputBuffer = "";

void setup() {
  Serial.begin(115200);
  customKeypad.begin();

  myServo.attach(SERVO_PIN);
  myServo.write(90); // 開機先轉到中間 90 度
}

void loop() {
  // 1. 正向：偵測 4x4 按鈕按下，傳送 "K:<按鍵>" 給 Unity
  customKeypad.tick();
  while (customKeypad.available()) {
    keypadEvent e = customKeypad.read();
    if (e.bit.EVENT == KEY_JUST_PRESSED) {
      Serial.print("K:");
      Serial.println((char)e.bit.KEY);
    }
  }

  // 2. 反向：接收 Unity 傳來的 "M:<0~180>" 控制 SG-90 馬達
  while (Serial.available() > 0) {
    char c = Serial.read();
    if (c == '\n') {
      inputBuffer.trim();
      if (inputBuffer.startsWith("M:")) {
        int angle = inputBuffer.substring(2).toInt();
        angle = constrain(angle, 0, 180);
        myServo.write(angle);
      }
      inputBuffer = "";
    } else {
      inputBuffer += c;
    }
  }
}
