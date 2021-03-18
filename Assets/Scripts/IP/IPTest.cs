using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using System.Net;

public class IPTest : MonoBehaviour
{
    public string donwnloadUrl;
    public string appointName;

    private void OnGUI()
    {
        if (GUILayout.Button("Download1"))
        {
            Download1();
        }

        GUILayout.Space(20);
        if (GUILayout.Button("DownloadNew"))
        {
            Download2();
        }
        if (GUILayout.Button("StopDownload"))
        {
            IPDownloadManager.GetInstance().StopDownloadJob(donwnloadUrl);
        }
    }

    private void Download1()
    {
        StartCoroutine(DownloadCor());
    }

    private void Download2()
    {
        IPDownloadManager.GetInstance().StartDownloadJob(donwnloadUrl, appointName);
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
    }

    private IEnumerator DownloadHeadCor()
    {
        using (UnityWebRequest www = UnityWebRequest.Head(donwnloadUrl))
        {
            yield return www.SendWebRequest();

            if (!www.isNetworkError || !www.isHttpError)
            {
                Debug.Log(www.GetRequestHeader(""));
            }
        }
    }
}
