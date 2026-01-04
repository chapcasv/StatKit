using MCP.DataModel.Utils;
using MCP.DataModels.BaseModels;
using MCP.Mmo.DataModels.Common;
using MCP.Mmo.DataModels.Request;
using MCP.Mmo.DataModels.Response;
using MCP.Mmo.Utils;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace MCP.Mmo.Manager
{
    public class MmoApiManager
    {
        public string apiUrl = "";
        public string apiVersion = "";
        public int timeOut = 100;
        public string apiSecretKey = "";
        private static MmoApiManager _instance;
        private bool _isInitialized = false;

        public MmoApiManager() {
        }

        public static MmoApiManager GetInstance()
        {
            if (_instance == null)
                _instance = new MmoApiManager();

            return _instance;

        }

        public void CompleteInitialization()
        {
            this._isInitialized = true;
        }
        public bool IsInitialized()
        {
            return _isInitialized;
        }

        #region Game APIs
        public void SendEvent(MmoEventType eventName, string eventDetails, int eventValue = 0, Action<SendEventResponse> onCompleteCallback = null, Action<int, string> onErrorCallback = null, Action onTimeoutCallback = null)
        {
            this.SendEvent(eventName.ToString(), eventDetails, eventValue, onCompleteCallback, onErrorCallback, onTimeoutCallback);
        }
        public void SendEvent(string eventName, string eventDetails, int eventValue = 0, Action<SendEventResponse> onCompleteCallback = null, Action<int, string> onErrorCallback = null, Action onTimeoutCallback = null)
        {
            SendEventRequest r = new SendEventRequest(eventName, eventDetails, eventValue);
            r.SetPOSTMethod();

            //call to send api
            SendApi<SendEventResponse>(
                MmoApiEndpoints.API_SEND_EVENT,
                r,
                (result) =>
                {
                    if (onCompleteCallback != null)
                    {
                        onCompleteCallback(result);
                    }

                },
                (errorStatus, errorMessage) =>
                {
                    Debug.Log("Error: " + errorStatus);
                    //do some other processing here
                    if (onErrorCallback != null)
                    {
                        onErrorCallback(errorStatus, errorMessage);
                    }

                },
                () =>
                {
                    if (onTimeoutCallback != null)
                    {
                        onTimeoutCallback();
                    }
                }
            );
        }

        public void GetRemoteConfig(Action<GetRemoteConfigResponse> onCompleteCallback, Action<int, string> onErrorCallback = null, Action onTimeoutCallback = null)
        {
            GetRemoteConfigRequest r = new GetRemoteConfigRequest();
            r.SetPOSTMethod();

            //call to send api
            SendApi<GetRemoteConfigResponse>(
                MmoApiEndpoints.API_GET_REMOTE_CONFIG,
                r,
                (result) =>
                {
                    if (onCompleteCallback != null)
                    {
                        onCompleteCallback(result);
                    }

                },
                (errorStatus, errorMessage) =>
                {
                    Debug.Log("Error: " + errorStatus);
                    //do some other processing here
                    if (onErrorCallback != null)
                    {
                        onErrorCallback(errorStatus, errorMessage);
                    }

                },
                () =>
                {
                    if (onTimeoutCallback != null)
                    {
                        onTimeoutCallback();
                    }
                }
            );
        }
        public void GetAccountBannedStatus(Action<GetAccountBannedStatusResponse> onCompleteCallback, Action<int, string> onErrorCallback = null, Action onTimeoutCallback = null)
        {
            GetAccountBannedStatusRequest r = new GetAccountBannedStatusRequest();
            r.SetPOSTMethod();

            //call to send api
            SendApi<GetAccountBannedStatusResponse>(
                MmoApiEndpoints.API_GET_ACCOUNT_BANNED_STATUS,
                r,
                (result) =>
                {
                    if (onCompleteCallback != null)
                    {
                        onCompleteCallback(result);
                    }

                },
                (errorStatus, errorMessage) =>
                {
                    Debug.Log("Error: " + errorStatus);
                    //do some other processing here
                    if (onErrorCallback != null)
                    {
                        onErrorCallback(errorStatus, errorMessage);
                    }

                },
                () =>
                {
                    if (onTimeoutCallback != null)
                    {
                        onTimeoutCallback();
                    }
                }
            );
        }

        public void UpdateAccountBannedStatus(AccountBannedStatus bannedStatus, Action<UpdateAccountBannedStatusResponse> onCompleteCallback, Action<int, string> onErrorCallback = null, Action onTimeoutCallback = null)
        {
            UpdateAccountBannedStatusRequest r = new UpdateAccountBannedStatusRequest(bannedStatus);
            r.SetPOSTMethod();

            //call to send api
            SendApi<UpdateAccountBannedStatusResponse>(
                MmoApiEndpoints.API_UPDATE_ACCOUNT_BANNED_STATUS,
                r,
                (result) =>
                {
                    if (onCompleteCallback != null)
                    {
                        onCompleteCallback(result);
                    }

                },
                (errorStatus, errorMessage) =>
                {
                    Debug.Log("Error: " + errorStatus);
                    //do some other processing here
                    if (onErrorCallback != null)
                    {
                        onErrorCallback(errorStatus, errorMessage);
                    }

                },
                () =>
                {
                    if (onTimeoutCallback != null)
                    {
                        onTimeoutCallback();
                    }
                }
            );
        }

        public void UpdateAccountData(string characterData, Action<UpdateAccountDataResponse> onCompleteCallback, Action<int, string> onErrorCallback = null, Action onTimeoutCallback = null)
        {
            UpdateAccountDataRequest r = new UpdateAccountDataRequest(characterData, this.apiSecretKey);
            r.SetPOSTMethod();

            //call to send api
            SendApi<UpdateAccountDataResponse>(
                MmoApiEndpoints.API_UPDATE_ACCOUNT_DATA,
                r,
                (result) =>
                {
                    if (onCompleteCallback != null)
                    {
                        onCompleteCallback(result);
                    }

                },
                (errorStatus, errorMessage) =>
                {
                    Debug.Log("Error: " + errorStatus);
                    //do some other processing here
                    if (onErrorCallback != null)
                    {
                        onErrorCallback(errorStatus, errorMessage);
                    }

                },
                () =>
                {
                    if (onTimeoutCallback != null)
                    {
                        onTimeoutCallback();
                    }
                }
            );
        }


        #endregion Game APIs

        #region buildHash
        public void RegisterBuildHash(string appVersion, int buildNumber, string buildHash, Action<RegisterBuildHashResponse> onCompleteCallback, Action<int, string> onErrorCallback = null, Action onTimeoutCallback = null)
        {
            RegisterBuildHashRequest r = new RegisterBuildHashRequest(appVersion, buildNumber, buildHash, this.apiSecretKey);
            r.SetPOSTMethod();

            //call to send api
            SendApi<RegisterBuildHashResponse>(
                MmoApiEndpoints.API_REGISTER_BUILD_HASH,
                r,
                (result) =>
                {
                    if (onCompleteCallback != null)
                    {
                        onCompleteCallback(result);
                    }

                },
                (errorStatus, errorMessage) =>
                {
                    Debug.Log("Error: " + errorStatus);
                    //do some other processing here
                    if (onErrorCallback != null)
                    {
                        onErrorCallback(errorStatus, errorMessage);
                    }

                },
                () =>
                {
                    if (onTimeoutCallback != null)
                    {
                        onTimeoutCallback();
                    }
                }
            );
        }

        public void CheckBuildHash(int buildNumber, string buildHash, Action<CheckBuildHashResponse> onCompleteCallback, Action<int, string> onErrorCallback = null, Action onTimeoutCallback = null)
        {
            CheckBuildHashRequest r = new CheckBuildHashRequest(buildNumber, buildHash);
            r.SetPOSTMethod();

            //call to send api
            SendApi<CheckBuildHashResponse>(
                MmoApiEndpoints.API_CHECK_BUILD_HASH,
                r,
                (result) =>
                {
                    if (onCompleteCallback != null)
                    {
                        onCompleteCallback(result);
                    }

                },
                (errorStatus, errorMessage) =>
                {
                    Debug.Log("Error: " + errorStatus);
                    //do some other processing here
                    if (onErrorCallback != null)
                    {
                        onErrorCallback(errorStatus, errorMessage);
                    }

                },
                () =>
                {
                    if (onTimeoutCallback != null)
                    {
                        onTimeoutCallback();
                    }
                }
            );
        }

        #endregion buildHash
        #region NetworkHandler 

#if !UNITY_WEBGL
        public async void SendApi<TResult>(string apiName, BaseMmoRequest request, Action<TResult> successCallback, Action<int, string> errorCallback, Action timeoutCallback) where TResult : BaseMmoResponse
        {
#else
        public void SendApi<TResult>(string apiName, BaseMmoRequest request, Action<TResult> successCallback, Action<int, string> errorCallback, Action timeoutCallback) where TResult : BaseMmoResponse
        {
#endif
            // check param setup
            if (apiUrl == "" && apiVersion == "" && apiSecretKey == "")
            {
                if (errorCallback != null)
                {
                    errorCallback(-2, "API Manager has not been initialized");
                }

                return;
            }
            // check internet connection
            if (Application.internetReachability == NetworkReachability.NotReachable)
            {
                timeoutCallback();
                return;
            }
            //prepare request

            var formData = System.Text.Encoding.UTF8.GetBytes(request.ToJson());

            string apiUrlToPost = apiUrl + "/" + apiVersion + "/" + apiName;
            Debug.Log("Request: " + request.ToJson());
            Debug.Log("API URL: " + apiUrlToPost);
#if !UNITY_WEBGL
            //using (UnityWebRequest www = new UnityWebRequest(apiUrlToPost, UnityWebRequest.kHttpVerbPOST))
            using (UnityWebRequest www = new UnityWebRequest(apiUrlToPost, request.GetHttpMethod()))
            {
                if (request.GetHttpMethod() != UnityWebRequest.kHttpVerbGET)
                {
                    www.uploadHandler = new UploadHandlerRaw(formData);
                }
                www.downloadHandler = new DownloadHandlerBuffer();
                www.timeout = timeOut;
                www.certificateHandler = new MmoMegacombatCertificateHandler();

                foreach (KeyValuePair<string, string> i in request.GetRequestHeaders())
                {
                    www.SetRequestHeader(i.Key, i.Value);
                }

                // calculate api key
                string apiKey = DataUtils.Md5Sum(apiVersion + apiName + request.deviceId + apiSecretKey);
                www.SetRequestHeader(MmoApiSettings.HEADER_API_KEY, apiKey);
                var asyncOp = www.SendWebRequest();

                // await until it's done: 
                while (asyncOp.isDone == false)
                {
                    await Task.Delay(1000 / 30);//30 hertz
                }
                ProcessApiResponse(apiName, successCallback, errorCallback, timeoutCallback, www);
            }
#else
            UnityWebRequest www = new UnityWebRequest(apiUrlToPost, request.GetHttpMethod());
            if (request.GetHttpMethod() != UnityWebRequest.kHttpVerbGET)
            {
                www.uploadHandler = new UploadHandlerRaw(formData);
            }
            
            www.downloadHandler = new DownloadHandlerBuffer();
            www.timeout = timeOut;

            www.SetRequestHeader("x-api-key", this.apiSecretKey);
            www.SetRequestHeader("Content-Type", "application/json");
            www.SetRequestHeader("accept", "application/json");
            ProcessApiResponseCoroutine<TResult>(apiName, successCallback, errorCallback, timeoutCallback, www);
#endif
#if !UNITY_WEBGL
        }
#else
        }
#endif

#if !UNITY_WEBGL
        private void ProcessApiResponse<TResult>(string apiName, Action<TResult> successCallback, Action<int, string> errorCallback, Action timeoutCallback, UnityWebRequest www) where TResult : BaseMmoResponse
        {
#else
        public IEnumerator ProcessApiResponseCoroutine<TResult>(string apiName, Action<TResult> successCallback, Action<int, string> errorCallback, Action timeoutCallback, UnityWebRequest www) where TResult : BaseMmoResponse
        {
            yield return www.SendWebRequest();
#endif
            Debug.Log("Start processing api response");
            if (www.result != UnityWebRequest.Result.Success)
            {
                switch (www.result)
                {
                    case UnityWebRequest.Result.ConnectionError:
                        Debug.Log("API timeout");
                        timeoutCallback();
                        break;
                    case UnityWebRequest.Result.DataProcessingError:
                        Debug.Log("API data processing error");
                        timeoutCallback();
                        break;
                    case UnityWebRequest.Result.ProtocolError:
                        Debug.Log("Response: " + www.downloadHandler.text);
                        errorCallback(-999, "Cannot parse response to json");
                        break;
                    default:
                        Debug.Log("API Unknown error");
                        timeoutCallback();
                        break;
                }
            }
            else
            {

                if (www.downloadHandler.text != null)
                {
                    Debug.Log("Response: " + www.downloadHandler.text);

                    // handle error in response
                    GenericMmoResponse<TResult> result = new GenericMmoResponse<TResult>();
                    try
                    {
                        result = DataUtils.CreateFromJSON<GenericMmoResponse<TResult>>(www.downloadHandler.text);
                        //Debug.Log("Parsed result: " + result.ToJson());
                    }
                    catch (Exception e)
                    {
                        Debug.Log(e.StackTrace);
                        //errorCallback (-1);
                        result.status = -1;
                    }


                    if (result != null && result.status == 0)
                    {
                        //save cache to runtime
                        //SDKUtils.Log(result.cache.ToJson());

                        if (null != result.data)
                        {
                            // if callback need handle through queue, so register callback to queue
                            // validate checksum
                            string calculatedChecksum = (DataUtils.Md5Sum(result.data.ToJson() + this.apiSecretKey)).Substring(24, 8);
                            //Debug.Log("Calcualted checksum: " + calculatedChecksum + " received checksum: " + result.checksum);
                            if (result.checksum != calculatedChecksum)
                            {
                                //Debug.Log("API checksum failed");
                                //errorCallback(-998, "API checksum failed");
                                // TODO: add another method for checksum
                                successCallback(result.data);
                            }
                            else
                            {
                                successCallback(result.data);
                            }
                        }
                        else
                        {
                            // if callback need handle through queue, so register callback to queue
                            successCallback(result.data);
                        }
                    }
                    else
                    {
                        int resultErrorCode = (result == null) ? -1 : result.status;

                        // if callback need handle through queue, so register callback to queue

                        if (result != null && result.data != null)
                        {
                            errorCallback(resultErrorCode, result.error);
                        }
                        else
                        {
                            errorCallback(-1, "Unknown API error");
                        }
                    }
                }
                else
                {
                    Debug.LogError(apiName + ": Error message: Response is null");
                    errorCallback(-1, "Unknown API error");
                }
                www.Dispose();
            }
        }

        #endregion NetworkHandler
    }

    public class MmoMegacombatCertificateHandler : CertificateHandler
    {
        protected override bool ValidateCertificate(byte[] certificateData)
        {
            // Simply return true no matter what
            return true;
        }
    }

}
