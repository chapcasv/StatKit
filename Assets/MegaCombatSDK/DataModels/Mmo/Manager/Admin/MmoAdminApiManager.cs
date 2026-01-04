using MCP.DataModel.Utils;
using MCP.DataModels.BaseModels;
using MCP.Mmo.DataModels.Admin.Request;
using MCP.Mmo.DataModels.Common;
using MCP.Mmo.DataModels.Request;
using MCP.Mmo.DataModels.Response;
using MCP.Mmo.DataModels.Response.Admin;
using MCP.Mmo.Utils;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace MCP.Mmo.Manager.Admin
{
    public class MmoAdminApiManager
    {
        public string apiUrl = "";
        public string apiVersion = "";
        public int timeOut = 100;
        public string apiSecretKey = "";
        private static MmoAdminApiManager _instance;
        private bool _isInitialized = false;

        public MmoAdminApiManager() { 
        }

        public static MmoAdminApiManager GetInstance()
        {
            if (_instance == null)
                _instance = new MmoAdminApiManager();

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

        #region Admin API
        public void RegisterAdminDevice(Action<RegisterAdminDeviceResponse> onCompleteCallback = null, Action<int, string> onErrorCallback = null, Action onTimeoutCallback = null)
        {
            RegisterAdminDeviceRequest r = new RegisterAdminDeviceRequest();
            r.SetPOSTMethod();

            //call to send api
            SendApi<RegisterAdminDeviceResponse>(
                MmoAdminApiEndpoints.API_REGISTER_ADMIN_DEVICE,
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

        public void GetPlayerData(int userId, Action<GetPlayerDataResponse> onCompleteCallback = null, Action<int, string> onErrorCallback = null, Action onTimeoutCallback = null)
        {
            GetPlayerDataRequest r = new GetPlayerDataRequest(userId);
            r.SetPOSTMethod();

            //call to send api
            SendApi<GetPlayerDataResponse>(
                MmoAdminApiEndpoints.API_GET_PLAYER_DATA,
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

        public void SearchPlayer(string username, Action<SearchPlayerResponse> onCompleteCallback = null, Action<int, string> onErrorCallback = null, Action onTimeoutCallback = null)
        {
            SearchPlayerRequest r = new SearchPlayerRequest(username);
            r.SetPOSTMethod();

            //call to send api
            SendApi<SearchPlayerResponse>(
                MmoAdminApiEndpoints.API_SEARCH_PLAYER,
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

        public void CreateAdminTask(int userId, string taskName, string taskDetail, Action<CreateAdminTaskResponse> onCompleteCallback = null, Action<int, string> onErrorCallback = null, Action onTimeoutCallback = null)
        {
            CreateAdminTaskRequest r = new CreateAdminTaskRequest(userId, taskName, taskDetail);
            r.SetPOSTMethod();

            //call to send api
            SendApi<CreateAdminTaskResponse>(
                MmoAdminApiEndpoints.API_CREATE_ADMIN_TASK,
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

        public void CreateAdminTask(int userId, AdminTaskType taskName, string taskDetail, Action<CreateAdminTaskResponse> onCompleteCallback = null, Action<int, string> onErrorCallback = null, Action onTimeoutCallback = null)
        {
            CreateAdminTaskRequest r = new CreateAdminTaskRequest(userId, taskName.ToString(), taskDetail);
            r.SetPOSTMethod();

            //call to send api
            SendApi<CreateAdminTaskResponse>(
                MmoAdminApiEndpoints.API_CREATE_ADMIN_TASK,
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

        public void GetAdminTasks(Action<GetAdminTasksResponse> onCompleteCallback = null, Action<int, string> onErrorCallback = null, Action onTimeoutCallback = null)
        {
            GetAdminTasksRequest r = new GetAdminTasksRequest();
            r.SetPOSTMethod();

            //call to send api
            SendApi<GetAdminTasksResponse>(
                MmoAdminApiEndpoints.API_GET_ADMIN_TASKS,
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

        public void CompleteAdminTask(int taskId, AdminTaskStatusType taskStatus, Action<CompleteAdminTaskResponse> onCompleteCallback = null, Action<int, string> onErrorCallback = null, Action onTimeoutCallback = null)
        {
            CompleteAdminTaskRequest r = new CompleteAdminTaskRequest(taskId, taskStatus);
            r.SetPOSTMethod();

            //call to send api
            SendApi<CompleteAdminTaskResponse>(
                MmoAdminApiEndpoints.API_COMPLETE_ADMIN_TASK,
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

        public void ActivateCodes(List<AccountActivateCodeRequest> requestList, Action<ActivateCodesResponse> onCompleteCallback = null, Action<int, string> onErrorCallback = null, Action onTimeoutCallback = null)
        {
            ActivateCodesRequest r = new ActivateCodesRequest(requestList);
            r.SetPOSTMethod();

            //call to send api
            SendApi<ActivateCodesResponse>(
                MmoAdminApiEndpoints.API_ACTIVATE_CODES,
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

        public void VerifyPurchase(string packageName, string productId, string receipt, string transactionId, string deviceOS, string username, Action<VerifyPurchaseResponse> onCompleteCallback, Action<int, string> onErrorCallback = null, Action onTimeoutCallback = null)
        {
            VerifyPurchaseRequest r = new VerifyPurchaseRequest(packageName, productId, receipt, transactionId, deviceOS, username);
            r.SetPOSTMethod();

            //call to send api
            SendApi<VerifyPurchaseResponse>(
                MmoAdminApiEndpoints.API_VERIFY_PURCHASE,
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

        public void SendOtp(string otp, string email, Action<SendOtpResponse> onCompleteCallback, Action<int, string> onErrorCallback = null, Action onTimeoutCallback = null)
        {
            SendOtpRequest r = new SendOtpRequest(otp, email);
            r.SetPOSTMethod();

            //call to send api
            SendApi<SendOtpResponse>(
                MmoAdminApiEndpoints.API_SEND_OTP,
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

        public void RestartServer(Action<RestartServerResponse> onCompleteCallback, Action<int, string> onErrorCallback = null, Action onTimeoutCallback = null)
        {
            RestartServerRequest r = new RestartServerRequest();
            r.SetPOSTMethod();

            //call to send api
            SendApi<RestartServerResponse>(
                MmoAdminApiEndpoints.API_RESTART_SERVER,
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

        public void DeployServer(Action<DeployServerResponse> onCompleteCallback, Action<int, string> onErrorCallback = null, Action onTimeoutCallback = null)
        {
            DeployServerRequest r = new DeployServerRequest();
            r.SetPOSTMethod();

            //call to send api
            SendApi<DeployServerResponse>(
                MmoAdminApiEndpoints.API_DEPLOY_SERVER,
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

        public void GetBuildHashs(Action<GetBuildHashsResponse> onCompleteCallback = null, Action<int, string> onErrorCallback = null, Action onTimeoutCallback = null)
        {
            GetBuildHashsRequest r = new GetBuildHashsRequest();
            r.SetPOSTMethod();

            //call to send api
            SendApi<GetBuildHashsResponse>(
                MmoAdminApiEndpoints.API_GET_BUILD_HASHS,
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

        public void GetRequestBannedUsers(Action<GetRequestBannedUsersResponse> onCompleteCallback = null, Action<int, string> onErrorCallback = null, Action onTimeoutCallback = null)
        {
            GetRequestBannedUsersRequest r = new GetRequestBannedUsersRequest();
            r.SetPOSTMethod();

            //call to send api
            SendApi<GetRequestBannedUsersResponse>(
                MmoAdminApiEndpoints.API_GET_REQUEST_BANNED_USERS,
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

        public void UpdateBannedStatusForUsers(AccountBannedStatus newBannedStatus, List<string> userList, Action<UpdateBannedStatusForUsersResponse> onCompleteCallback = null, Action<int, string> onErrorCallback = null, Action onTimeoutCallback = null)
        {
            UpdateBannedStatusForUsersRequest r = new UpdateBannedStatusForUsersRequest(newBannedStatus, userList);
            r.SetPOSTMethod();

            //call to send api
            SendApi<UpdateBannedStatusForUsersResponse>(
                MmoAdminApiEndpoints.API_UPDATE_BANNED_STATUS_FOR_USERS,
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

        #endregion Admin API

        #region NetworkHandler 

#if !UNITY_WEBGL
        public async void SendApi<TResult>(string apiName, BaseMmoAdminRequest request, Action<TResult> successCallback, Action<int, string> errorCallback, Action timeoutCallback) where TResult : BaseMmoResponse
        {
#else
        public void SendApi<TResult>(string apiName, BaseMmoAdminRequest request, Action<TResult> successCallback, Action<int, string> errorCallback, Action timeoutCallback) where TResult : BaseMmoResponse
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
            //Debug.Log("Request: " + request.ToJson());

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

                foreach (KeyValuePair<string, string> i in request.GetRequestHeaders())
                {
                    www.SetRequestHeader(i.Key, i.Value);
                }

                // calculate api key
                string apiKey = DataUtils.Md5Sum(apiVersion + apiName + request.adminDeviceId + apiSecretKey);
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
                        Debug.Log("Parsed result: " + result.ToJson());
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
                             successCallback(result.data);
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
}
