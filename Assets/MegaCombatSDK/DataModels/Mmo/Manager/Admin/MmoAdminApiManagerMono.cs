using MCP.DataModels.BaseModels;
using MCP.Mmo.DataModels.Common;
using MCP.Mmo.Manager;
using MCP.Mmo.Manager.Admin;
using System.Collections.Generic;
using UnityEngine;

public class MmoAdminApiManagerMono : MonoBehaviour
{
    [Header("Admin MMO api server configuration")]
    public string apiUrl = "";
    public string apiVersion = "";
    public string apiSecretKey = "";
    public int timeOut = 100;
    [Header("For testing only")]
    public int testUserId = 0;
    public int testTaskId = 0;
    public string testTaskDetail = "";
    [Header("Test verify purchase")]
    public string testPackageName = "com.megacombat.treasurehunter";
    public string testProductId = "";
    public string testReceipt = "";
    public string testOrderId = "";
    public string testDeviceOs = "";
    // Start is called before the first frame update
    void Start()
    {
        MmoAdminApiManager.GetInstance().apiUrl = apiUrl;
        MmoAdminApiManager.GetInstance().apiVersion = apiVersion;
        MmoAdminApiManager.GetInstance().apiSecretKey = apiSecretKey;
        MmoAdminApiManager.GetInstance().timeOut = timeOut;
        MmoAdminApiManager.GetInstance().CompleteInitialization();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TestRegisterAdminDevice()
    {
        
        MmoAdminApiManager.GetInstance().RegisterAdminDevice(
            (response) =>
            {
                Debug.Log("Response: " + response.ToJson());
            });
    }

    public void TestGetPlayerData()
    {
        MmoAdminApiManager.GetInstance().GetPlayerData(
            testUserId,
           (response) =>
           {
               Debug.Log("Response: " + response.ToJson());
           });
    }

    public void TestSearchPlayer()
    {
        MmoAdminApiManager.GetInstance().SearchPlayer(
            "uta",
           (response) =>
           {
               Debug.Log("Response: " + response.ToJson());
           });
    }

    public void TestCreateAdminTask()
    {
        MmoAdminApiManager.GetInstance().CreateAdminTask(
            testUserId,
            AdminTaskType.AddDiadmond,
            "{\"diamond\": 500}",
           (response) =>
           {
               Debug.Log("Response: " + response.ToJson());
           });
    }

    public void TestGetAdminTasks()
    {
        MmoAdminApiManager.GetInstance().GetAdminTasks(
           (response) =>
           {
               Debug.Log("Response: " + response.ToJson());
           });
    }

    public void TestCompleteAdminTask()
    {
        MmoAdminApiManager.GetInstance().CompleteAdminTask(
            testTaskId,
            AdminTaskStatusType.Completed,
           (response) =>
           {
               Debug.Log("Response: " + response.ToJson());
           });
    }

    public void TestActivateCodes()
    {
        List<AccountActivateCodeRequest> codes = new List<AccountActivateCodeRequest>
        { 
            new AccountActivateCodeRequest() { activationCode = "DS25-8155-51E1", username = "RMA"},
            new AccountActivateCodeRequest() { activationCode = "XXX", username = "RMA"}
        };

        MmoAdminApiManager.GetInstance().ActivateCodes(
            codes,
           (response) =>
           {
               Debug.Log("Response: " + response.ToJson());
           });
    }

    public void TestVerifyPurcahse()
    {
        MmoAdminApiManager.GetInstance().VerifyPurchase(
            testPackageName,
            testProductId,
            testReceipt,
            testOrderId,
            testDeviceOs,
            "butanido",
            (response) =>
            {
                if (response.isValidTransaction)
                {
                    Debug.Log("Good transaction: " + response.ToJson());
                }
                else
                {
                    Debug.Log("Validation failed: " + response.ToJson());
                }

            },
            (error, message) =>
            {
                Debug.Log("Error: " + error + " message: " + message);
            });
    }

    public void TestSendOtp()
    {
        MmoAdminApiManager.GetInstance().SendOtp(
            "12345",
            "butanido@gmail.com",
            (response) =>
            {

                Debug.Log("Response: " + response.ToJson());


            },
            (error, message) =>
            {
                Debug.Log("Error: " + error + " message: " + message);
            });
    }

    public void TestRestartServer()
    {
        MmoAdminApiManager.GetInstance().RestartServer(
            (response) =>
            {
                Debug.Log("Response: " + response.ToJson());
            },
            (error, message) =>
            {
                Debug.Log("Error: " + error + " message: " + message);
            });
    }

    public void TestDeployServer()
    {
        MmoAdminApiManager.GetInstance().DeployServer(
            (response) =>
            {
                Debug.Log("Response: " + response.ToJson());
            },
            (error, message) =>
            {
                Debug.Log("Error: " + error + " message: " + message);
            });
    }

    public void TestGetBuildHashs()
    {
        MmoAdminApiManager.GetInstance().GetBuildHashs(
            (response) =>
            {
                Debug.Log("Response: " + response.ToJson());
            },
            (error, message) =>
            {
                Debug.Log("Error: " + error + " message: " + message);
            });
    }

    public void TestGetRequestBannedUsers()
    {
        MmoAdminApiManager.GetInstance().GetRequestBannedUsers(
            (response) =>
            {
                foreach (GameAccount x in response.requestBannedAccounts)
                {
                    Debug.Log("Account: " + x.ToJson());
                }
            },
            (error, message) =>
            {
                Debug.Log("Error: " + error + " message: " + message);
            });
    }

    public void TestUpdateBannedStatusForUsers()
    {
        MmoAdminApiManager.GetInstance().UpdateBannedStatusForUsers(
            AccountBannedStatus.Banned,
            new List<string> { "Butanido", "tieuhacam"},
            (response) =>
            {
                Debug.Log("Response: " + response.ToJson());
            },
            (error, message) =>
            {
                Debug.Log("Error: " + error + " message: " + message);
            });
    }
}
