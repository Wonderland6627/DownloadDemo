using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using System.Net;

public class IPTest : MonoBehaviour
{
    //https://down.qq.com/qqweb/TIM/android_apk/tim.apk
    //https://dldir1.qq.com/qqfile/qq/PCTIM/TIM3.3.5/TIM3.3.5.22018.exe

    public string donwnloadUrl1;
    public string donwnloadUrl2;

    public string appointName;

    private void OnGUI()
    {
        /*if (GUILayout.Button("Download1"))
        {
            Download1();
        }*/

        if (GUILayout.Button("Download Job1"))
        {
            StartDownloadJob(donwnloadUrl1, appointName);
        }
        if (GUILayout.Button("Pause Job1"))
        {
            IPDownloadManager.GetInstance().PauseDownloadJob(donwnloadUrl1);
        }
        GUILayout.Space(20);

        if (GUILayout.Button("Download Job2"))
        {
            StartDownloadJob(donwnloadUrl2, appointName);
        }
        if (GUILayout.Button("Pause Job2"))
        {
            IPDownloadManager.GetInstance().PauseDownloadJob(donwnloadUrl2);
        }
    }

    private void StartDownloadJob(string url, string appointName)
    {
        IPDownloadManager.GetInstance().
            StartDownloadJob(url, appointName,
                             OnTotalSizeInfo,
                             OnRemainingSizeInfo,
                             OnDataReceive,
                             OnJobDownloading,
                             OnJobComplete
                             );
    }

    private void OnTotalSizeInfo(long size)
    {
        string withUnit = "";
        IPDownloadExtension.ConverSize(size, ref withUnit);
        Debug.Log("总大小：" + withUnit);
    }

    private void OnRemainingSizeInfo(long remainingSize)
    {
        string withUnit = "";
        IPDownloadExtension.ConverSize(remainingSize, ref withUnit);
        Debug.Log("剩余大小：" + withUnit);
    }

    private void OnDataReceive(float progress)
    {
        Debug.LogFormat("下载进度：{0:N2}%", progress * 100);
    }

    private void OnJobDownloading(long downloadSize)
    {
        string withUnit = "";
        IPDownloadExtension.ConverSize(downloadSize, ref withUnit);
        Debug.Log("已下载大小：" + withUnit);
    }

    private void OnJobComplete(long totalSize)
    {
        string withUnit = "";
        IPDownloadExtension.ConverSize(totalSize, ref withUnit);
        Debug.Log("下载完成：" + totalSize);
    }

    /*private void Download1()
    {
        StartCoroutine(DownloadCor());
    }

    private IEnumerator DownloadCor()
    {
        DownloadJobHandler job = new DownloadJobHandler(donwnloadUrl, appointName);    
        job.OnReceiveTotalLengthEvent += (length) => { Debug.Log(length); };
        job.OnReceiveRemainingLengthEvent += (length) => { Debug.Log(length); };
        job.OnReceiveDataEvent += (progress) => { Debug.Log(progress); };
        job.OnDownloadJobCompleteEvent += (str) => { Debug.Log(str); };

        using (UnityWebRequest www = UnityWebRequest.Get(donwnloadUrl))
        {
            www.chunkedTransfer = true;
            www.disposeDownloadHandlerOnDispose = true;
            www.SetRequestHeader("Range", "bytes=" + job.FileDownloadedLength + "-");
            www.downloadHandler = job;

            yield return www.SendWebRequest();

            if (www.isNetworkError || www.isHttpError)
            {
                Debug.LogFormat("下载文件{0}失败，失败原因{1}", job.fileInfo.FileName, www.error);
                job.DisposeJob(true);
            }
        }
    }*/
}
