Unity → Python Camera Streaming
================================

Unity 카메라(RenderTexture)를 JPG로 인코딩해 TCP로 전송하고,
Python(OpenCV)이 이를 실시간으로 수신·표시·주기적으로 저장하는 파이프라인입니다.

Unity 송신 스크립트는 두 가지 버전이 제공됩니다:
- CameraStreamer_v1.cs — 간단판 (기본 기능만, 설정 항목 최소화)
- CameraStreamer_v2.cs — 개선판 (Inspector에서 host/port/FPS/JPG 품질 조절, 안정성 로그/체크 추가)


1) 파일/폴더 구조
-----------------
```
unity-python-streaming/ 
 ├─ python/
 │   ├─ server.py
 │   └─ requirements.txt
 └─ unity/
     ├─ CameraStreamer_v1.cs
     └─ CameraStreamer_v2.cs
```


2) 요구 사항
-------------
- Python 3.8+
- Unity 2020+ (URP/3D 모두 가능)
- OpenCV GUI 창을 표시할 수 있는 로컬 환경
  (헤드리스 환경에서는 cv2.imshow / cv2.waitKey 부분을 주석 처리)


3) 설치 (Python)
-----------------
cd unity-python-streaming/python
python -m venv .venv

Windows:
.venv\Scripts\activate

macOS/Linux:
source .venv/bin/activate

pip install -r requirements.txt

requirements.txt:
opencv-python
numpy


4) 실행 순서
-------------
1. Python 서버 실행
   python server.py
   기본값: 카메라 1대, 포트 6000에서 대기
   로그에 "Listening on port 6000..." 출력 시 준비 완료

2. Unity 설정
   - 카메라 오브젝트에 CameraStreamer_v1 또는 CameraStreamer_v2 추가
   - RenderTexture 생성 후 renderTexture 필드에 할당
   - port를 Python과 동일하게 설정 (첫 번째 카메라는 6000, 두 번째는 6001 …)
   - Play 버튼을 누르면 Python 쪽에 "Connected by ..." 로그와 함께 OpenCV 창 표시

3. 종료
   - Python 창에서 ESC 키를 누르면 종료
   - 카메라당 max_per_camera 장(기본 30장) 저장 후 자동 종료


5) Python 설정 (server.py)
----------------------------
- camera_count = 1 : 카메라 수
- base_save_dir = "C:\camera_output" : 저장 루트 경로
- save_interval = 2 : 저장 주기(초)
- max_per_camera = 30 : 카메라당 저장할 최대 장수
- current_time - connect_time[i] > 3 : 연결 후 3초 뒤부터 저장 시작 (숫자 변경 가능)

저장 위치: camera_output/camera_{i}/
파일명: Unix timestamp 기반 (예: 1692841234.jpg)


6) Unity 설정
---------------
v1 (간단판)
- 필드: renderTexture, port
- 전송 FPS: 고정 30
- JPG 품질: 고정 50

v2 (개선판)
- Inspector에서 추가 설정 가능:
  host (기본 127.0.0.1)
  port (기본 6000)
  targetFps
  jpgQuality (1~100)
- 안정성 체크 및 로그 강화
- 프로토콜은 v1과 동일, Python 코드 수정 필요 없음

v1 vs v2 비교
--------------
항목          v1 (간단판)              v2 (개선판)
---------------------------------------------------------------
설정          최소                     host/port/FPS/JPG 품질 조절
FPS           30 고정                  Inspector에서 변경 가능
JPG 품질      50 고정                  1~100 범위 조절 가능
안정성        기본 수준                스트림 상태 점검 및 예외 처리 강화


7) 다중 카메라
---------------
- Python: camera_count = N 으로 변경
- Unity: 카메라 N개 배치, 각 카메라에 Streamer 추가
  - 포트는 6000, 6001, 6002 … 로 고유하게 지정
  - 각 카메라마다 서로 다른 RenderTexture를 할당해야 함


8) 트러블슈팅
--------------
- 포트 충돌
  OSError: [WinError 10048] 에러 발생 시 다른 포트 사용

- RenderTexture 미지정
  Unity 콘솔에 "카메라 또는 RenderTexture가 설정되지 않았습니다."
  → RenderTexture 생성 후 컴포넌트에 할당

- 색감 차이
  Unity Linear Color Space에서 OpenCV로 볼 때 색감 다르게 보일 수 있음
  → Project Settings → Player → Other Settings → Color Space → Gamma로 설정

- 원격/헤드리스 환경
  cv2.imshow / cv2.waitKey 동작하지 않음
  → 주석 처리하고 저장만 수행


========================================
English Version
========================================

Unity → Python Camera Streaming
--------------------------------
This project streams Unity Camera (RenderTexture) frames as JPG images via TCP.
A Python server receives the frames, displays them with OpenCV, and periodically saves them.

Two Unity sender scripts:
- CameraStreamer_v1.cs — minimal version (basic functionality, fewer settings)
- CameraStreamer_v2.cs — enhanced version (configurable host/port/FPS/JPG quality, improved safety)

Folder Structure
----------------
```
unity-python-streaming/ 
 ├─ python/
 │   ├─ server.py
 │   └─ requirements.txt
 └─ unity/
     ├─ CameraStreamer_v1.cs
     └─ CameraStreamer_v2.cs
```

Requirements
------------
- Python 3.8+
- Unity 2020+
- Local environment with GUI (OpenCV window)

Installation (Python)
---------------------
cd unity-python-streaming/python
python -m venv .venv
.venv\Scripts\activate   (Windows)
source .venv/bin/activate (macOS/Linux)

pip install -r requirements.txt

requirements.txt:
opencv-python
numpy

Run Order
---------
1. Run Python server
   python server.py
   Default: 1 camera, port 6000
   Logs: "Listening on port 6000..."

2. In Unity
   - Add CameraStreamer_v1 or v2 to a Camera
   - Create and assign RenderTexture
   - Set port = 6000 (or 6001, 6002 … for multiple cameras)
   - Press Play → Python logs "Connected by ..." and OpenCV window appears

3. Exit
   - Press ESC in Python window
   - Or auto exit after max_per_camera frames (default 30)

Python Configuration
--------------------
- camera_count = 1
- base_save_dir = "C:\camera_output"
- save_interval = 2
- max_per_camera = 30
- Delay start: current_time - connect_time[i] > 3

Frames saved in camera_output/camera_{i}/
Filenames = Unix timestamp (e.g. 1692841234.jpg)

Unity Configuration
-------------------
v1 (Minimal)
- Fields: renderTexture, port
- Fixed 30 FPS
- JPG quality fixed at 50

v2 (Enhanced)
- Fields: host, port, targetFps, jpgQuality
- Adjustable FPS and quality
- Safety checks and better logging
- Protocol compatible with v1

Comparison
----------
Item         v1 (Minimal)          v2 (Enhanced)
------------------------------------------------
Settings     Minimal               host/port/FPS/JPG quality
FPS          Fixed 30              Adjustable
JPG Quality  Fixed 50              1~100 adjustable
Safety       Basic                 Stream checks, improved error handling

Multi-Camera
------------
Python: camera_count = N
Unity: attach CameraStreamer to N cameras
Ports: 6000, 6001, 6002 … unique per camera
Each camera requires its own RenderTexture

Troubleshooting
---------------
- Port already in use → change to free port
- Missing RenderTexture → create and assign
- Color mismatch → set Unity Player Color Space = Gamma
- Headless environment → comment out cv2.imshow / waitKey
