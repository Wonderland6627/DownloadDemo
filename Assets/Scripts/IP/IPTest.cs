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
            IPDownloadManager.GetInstance().StartDownloadJob(donwnloadUrl1, appointName);
        }
        if (GUILayout.Button("Stop Job1"))
        {
            IPDownloadManager.GetInstance().StopDownloadJob(donwnloadUrl1);
        }
        GUILayout.Space(20);

        if (GUILayout.Button("Download Job2"))
        {
            IPDownloadManager.GetInstance().StartDownloadJob(donwnloadUrl2, appointName);
        }
        if (GUILayout.Button("Stop Job2"))
        {
            IPDownloadManager.GetInstance().StopDownloadJob(donwnloadUrl2);
        }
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
