using UnityEngine;
using System.Net.Sockets;
using System.IO;
using System.Collections;

/// <summary>
/// Attach to a Camera. Requires a RenderTexture assigned in the inspector.
/// Sends JPG-encoded frames to a Python TCP server (length-prefix: uint32 little-endian).
/// </summary>
public class CameraStreamer : MonoBehaviour
{
    [Header("Streaming")]
    public RenderTexture renderTexture;
    public int port = 6000;                  // 카메라마다 고유 포트 (ex: 6000, 6001, ...)
    public string host = "127.0.0.1";        // 로컬 테스트: 127.0.0.1
    public int targetFps = 30;               // 전송 FPS
    [Range(1,100)] public int jpgQuality = 50;

    private TcpClient client;
    private NetworkStream stream;
    private Texture2D tex;
    private Camera cam;
    private bool running = false;

    private WaitForSeconds wait;

    void Start()
    {
        cam = GetComponent<Camera>();
        if (cam == null || renderTexture == null)
        {
            Debug.LogError("카메라 또는 RenderTexture가 설정되지 않았습니다.");
            return;
        }

        cam.targetTexture = renderTexture;
        tex = new Texture2D(renderTexture.width, renderTexture.height, TextureFormat.RGB24, false);
        wait = new WaitForSeconds(1.0f / Mathf.Max(1, targetFps));

        try
        {
            client = new TcpClient(host, port);
            stream = client.GetStream();
            running = true;
            StartCoroutine(SendLoop());
            Debug.Log($"[CameraStreamer] 연결 성공 host={host} port={port}");
        }
        catch (SocketException ex)
        {
            Debug.LogError($"[CameraStreamer] 연결 실패: {ex.Message}");
        }
    }

    IEnumerator SendLoop()
    {
        while (running)
        {
            SendFrame();
            yield return wait;
        }
    }

    void SendFrame()
    {
        if (stream == null || !stream.CanWrite) return;

        // RenderTexture -> Texture2D
        RenderTexture.active = renderTexture;
        tex.ReadPixels(new Rect(0, 0, renderTexture.width, renderTexture.height), 0, 0);
        tex.Apply();
        RenderTexture.active = null;

        // JPG 인코딩 (품질 조절 가능)
        byte[] imageBytes = tex.EncodeToJPG(Mathf.Clamp(jpgQuality, 1, 100));

        try
        {
            // 길이 프리픽스(uint32, little-endian) + 바디
            using (BinaryWriter writer = new BinaryWriter(stream, System.Text.Encoding.Default, true))
            {
                writer.Write((uint)imageBytes.Length);
                writer.Write(imageBytes);
                writer.Flush();
            }
#if UNITY_EDITOR
            // Debug.Log($"[CameraStreamer] Sent {imageBytes.Length} bytes to {host}:{port}");
#endif
        }
        catch (System.Exception e)
        {
            Debug.LogWarning($"[CameraStreamer] 전송 실패: {e.Message}");
            running = false;
        }
    }

    void OnApplicationQuit()
    {
        running = false;
        try { stream?.Close(); } catch {}
        try { client?.Close(); } catch {}
    }
}
