using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>
/// 下载拓展方法
/// </summary>
public class IPDownloadExtension
{
    public const string DownloadFileNameSuffix = ".ipt";
    public static string DownloadFileSavePathPrefix = Application.dataPath + "/../";

    /// <summary>
    /// 通过URL获取文件名
    /// 先检查最后一部分作为文件名是否合法，否则使用Hash代替
    /// </summary>
    public static string GetNameByUrl(string url)
    {
        if (string.IsNullOrEmpty(url))
        {
            return "";
        }

        string alternativeName = url.Substring(url.LastIndexOf('/') + 1);//备选名称
        bool isLegal = CheckFileNameLegal(alternativeName);

        return isLegal ? alternativeName : alternativeName.GetHashCode().ToString();
    }

    /// <summary>
    /// 检查文件名是否合法
    /// </summary>
    public static bool CheckFileNameLegal(string fileName)
    {
        Regex regex = new Regex(@"^[^\/\:\*\?\""\<\>\|\,]+$");
        Match match = regex.Match(fileName);

        return match.Success;
    }

    public static void ConverSize(long size, ref string sizeWithUnit)
    {
        if (size < 1024.00)
        {
            sizeWithUnit = size.ToString("F2") + " B";
        }
        else if (size >= 1024.00 && size < 1048576)
        {
            sizeWithUnit = (size / 1024.00).ToString("F2") + " KB";
        }
        else if (size >= 1048576 && size < 1073741824)
        {
            sizeWithUnit = (size / 1024.00 / 1024.00).ToString("F2") + " MB";
        }
        else if (size >= 1073741824)
        {
            sizeWithUnit = (size / 1024.00 / 1024.00 / 1024.00).ToString("F2") + " GB";
        }
    }
}

/// <summary>
/// 正在下载文件的链接列表：包括Download、Stop
/// 只有当Done时才会移除
/// 并随时更新此类对应的文件
/// </summary>
public class DownloadingURLList
{
    public List<string> inDownloadingURLList = new List<string>();
}

public enum DownloadState
{
    Download,
    Stop,
    Done,
}

/// <summary>
/// 下载任务
/// </summary>
[System.Serializable]
public class IPDownloadJob
{
    public UnityWebRequest downloadRequest;
    public DownloadState jobState;
}

public class IPDownloadManager : MonoBehaviour
{
    private static IPDownloadManager _instance;

    public static IPDownloadManager GetInstance()
    {
        if (_instance == null)
        {
            GameObject go = new GameObject("IPDownloadManager");
            _instance = go.AddComponent<IPDownloadManager>();
        }

        return _instance;
    }

    /// <summary>
    /// URL:下载任务请求
    /// </summary>
    private Dictionary<string, IPDownloadJob> DownloadJobRequestTable = new Dictionary<string, IPDownloadJob>();

    public bool TryGetIPDownloadJob(string url, out IPDownloadJob job)
    {
        if (DownloadJobRequestTable.TryGetValue(url, out job))
        {
            return true;
        }

        return false;
    }

    /// <summary>
    /// 开始下载
    /// </summary>
    public void StartDownloadJob(string url, string appointName = "",
        Action<long> OnTotalLengthReceive = null,
        Action<long> OnRemainingLengthReceive = null,
        Action<float> OnDataReceive = null,
        Action<long> OnJobDownloading = null,
        Action<long> OnDownloadJobComplete = null)
    {
        string fileName = !string.IsNullOrEmpty(appointName) ? appointName : IPDownloadExtension.GetNameByUrl(url);
        DownloadFileInfo tempInfo = new DownloadFileInfo(fileName);
        if (File.Exists(tempInfo.FilePath))
        {
            Debug.Log(tempInfo.FileName + "已下载完成，请前往下载目录查看：" + tempInfo.FilePath);
            //todo 询问是否覆盖下载

            return;
        }

        IPDownloadJob downloadJob = null;
        if (TryGetIPDownloadJob(url, out downloadJob))//存在任务
        {
            if (downloadJob.jobState == DownloadState.Download)
            {
                Debug.Log(url + "任务正在下载，请等待");

                return;
            }
        }

        DownloadJobHandler jobHandler = new DownloadJobHandler(url);
        jobHandler.OnReceiveTotalLengthEvent += OnTotalLengthReceive;
        jobHandler.OnReceiveRemainingLengthEvent += OnRemainingLengthReceive;
        jobHandler.OnReceiveDataEvent += OnDataReceive;
        jobHandler.OnJobDownloadingEvent += OnJobDownloading;
        jobHandler.OnDownloadJobCompleteEvent += (str) =>
                 {
                     OnDownloadJobComplete.Invoke(jobHandler.FileTotalLength);
                     DownloadJobRequestTable.Remove(url);
                     Debug.Log(url + "下载完成");
                     RemoveDownloadJob(url);
                 };

        UnityWebRequest request = UnityWebRequest.Get(url);
        request.chunkedTransfer = true;
        request.disposeDownloadHandlerOnDispose = true;
        request.SetRequestHeader("Range", "bytes=" + jobHandler.FileDownloadedLength + "-");
        request.downloadHandler = jobHandler;
        request.SendWebRequest();

        downloadJob = new IPDownloadJob();
        downloadJob.jobState = DownloadState.Download;
        downloadJob.downloadRequest = request;

        DownloadJobRequestTable.Add(url, downloadJob);
        Debug.Log(url + "下载任务启动");

        AddDownloadJob(url);
    }

    /// <summary>
    /// 暂停下载任务
    /// </summary>
    public void PauseDownloadJob(string url)
    {
        IPDownloadJob downloadJob = null;
        if (!TryGetIPDownloadJob(url, out downloadJob))
        {
            Debug.Log("下载任务不存在：" + url);

            return;
        }

        DownloadJobHandler job = downloadJob.downloadRequest.downloadHandler as DownloadJobHandler;
        job.DisposeJob();

        downloadJob.jobState = DownloadState.Stop;
        downloadJob.downloadRequest.Abort();
        downloadJob.downloadRequest.Dispose();

        DownloadJobRequestTable.Remove(url);
        Debug.Log(url + "下载任务暂停");
    }

    /// <summary>
    /// 将下载任务添加至正在下载列表中 并做保存
    /// </summary>
    public void AddDownloadJob(string url)
    {
        //todo: add job into local urls list
    }

    /// <summary>
    /// 将下载任务从正在下载列表中移除 并做保存
    /// </summary>
    public void RemoveDownloadJob(string url)
    {
        //todo: remove job from local urls list
    }

    private void OnApplicationQuit()
    {
        foreach (var kpv in DownloadJobRequestTable)
        {
            var job = kpv.Value.downloadRequest.downloadHandler as DownloadJobHandler;
            job.DisposeJob();
            kpv.Value.downloadRequest.Dispose();
        }

        DownloadJobRequestTable.Clear();
    }
}