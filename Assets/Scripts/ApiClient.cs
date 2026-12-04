using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class ApiResult
{
    public bool Ok;
    public long Code;
    public string Text;
    public string Error;
}

// Nơi DUY NHẤT trong dự án dùng UnityWebRequest.
public class ApiClient : MonoBehaviour
{
    [SerializeField] private string baseUrl = "http://localhost:5254";

    public string Token;

    public void ClearToken()
    {
        Token = null;
    }

    public void Send(string method, string path, string jsonBody, Action<ApiResult> callback)
    {
        StartCoroutine(SendRoutine(method, path, jsonBody, callback));
    }

    private IEnumerator SendRoutine(string method, string path, string jsonBody, Action<ApiResult> callback)
    {
        var url = baseUrl + path;

        using var request = method == "GET"
            ? UnityWebRequest.Get(url)
            : UnityWebRequest.Post(url, string.IsNullOrEmpty(jsonBody) ? "{}" : jsonBody, "application/json");

        request.timeout = 10;
        if (!string.IsNullOrEmpty(Token))
            request.SetRequestHeader("Authorization", "Bearer " + Token);

        yield return request.SendWebRequest();

        // Đọc xong dữ liệu trước khi thoát khối using để request không bị giải phóng sớm.
        var result = new ApiResult
        {
            Code = request.responseCode,
            Text = request.downloadHandler != null ? request.downloadHandler.text : string.Empty
        };

        if (request.result == UnityWebRequest.Result.Success)
        {
            result.Ok = true;
        }
        else if (request.result == UnityWebRequest.Result.ConnectionError)
        {
            result.Error = "Không kết nối được máy chủ API. Hãy kiểm tra BE đã chạy chưa.";
        }
        else
        {
            result.Error = ReadError(result.Text, request.responseCode);
        }

        callback?.Invoke(result);
    }

    private static string ReadError(string body, long code)
    {
        try
        {
            var error = JsonUtility.FromJson<ErrorDto>(body);
            if (error != null && !string.IsNullOrEmpty(error.message))
                return error.message;
        }
        catch (ArgumentException)
        {
            // Body không phải JSON object (ví dụ lỗi 400 dạng errors) -> dùng mã lỗi.
        }

        return "Lỗi " + code;
    }
}
