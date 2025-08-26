using UnityEngine;
using System.Net.Sockets;
using System.IO;
using System.Collections;

public class CameraStreamer : MonoBehaviour
{
  public RenderTexture renderTexture;  
  public int port = 6000;              // 카메라마다 다르게 설정

  private TcpClient client;
  private NetworkStream stream;
  private Texture2D tex;
  private Camera cam;
  private bool running = false;

  void Start()
  {
    cam = GetComponent<Camera>();

    if (cam != null && renderTexture != null)
    {
      cam.targetTexture = renderTexture;
      tex = new Texture2D(renderTexture.width, renderTexture.height, TextureFormat.RGB24, false);

      try
      {
        client = new TcpClient("127.0.0.1", port);
        stream = client.GetStream();

        running = true;
        StartCoroutine(SendLoopCoroutine());

        Debug.Log($"[카메라 포트:{port}] 연결 성공");
      }
      catch (SocketException ex)
      {
        Debug.LogError($"[카메라 포트:{port}] 연결 실패: {ex.Message}");
      }
    }
    else
    {
      Debug.LogError("카메라 또는 RenderTexture가 설정되지 않았습니다.");
    }
  }

  IEnumerator SendLoopCoroutine()
  {
    while (running)
    {
      SendFrame(); // Unity API 안전하게 사용 가능
      yield return new WaitForSeconds(1.0f / 30f); // 30 FPS
    }
  }

  void SendFrame()
  {
    RenderTexture.active = renderTexture;
    tex.ReadPixels(new Rect(0, 0, renderTexture.width, renderTexture.height), 0, 0);
    tex.Apply();
    RenderTexture.active = null;

    byte[] imageBytes = tex.EncodeToJPG(50); // 압축률 조절 가능

    try
    {
      BinaryWriter writer = new BinaryWriter(stream);
      writer.Write(imageBytes.Length);
      writer.Write(imageBytes);
      writer.Flush();

      Debug.Log($"[포트:{port}] 전송 성공 - {imageBytes.Length} bytes");
    }
    catch
    {
      Debug.LogWarning($"[포트:{port}] 전송 실패");
    }
  }

  void OnApplicationQuit()
  {
    running = false;
    stream?.Close();
    client?.Close();
  }
}
