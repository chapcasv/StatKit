/// 1. 
/// 2. Follow the following guidance to setup in playfab
/// 1. https://learn.microsoft.com/en-us/gaming/playfab/features/authentication/platform-specific-authentication/apple-open-id
/// 2. https://github.com/lupidan/apple-signin-unity#quick-login
/// 3. Build to Xcode, Add capacity Sign in with Apple

namespace MCP.Authenticate
{

#if ENABLE_APPLE_SIGNIN
using AppleAuth;
using AppleAuth.Enums;
using AppleAuth.Extensions;
using AppleAuth.Interfaces;
using AppleAuth.Native;
using MCP;
    using MCP.DataModel.Utils;
    using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

#if UNITY_IOS
    public class AppleAuthenticator
    {
        public static AppleAuthenticator instance;

        public static AppleAuthenticator GetInstance()
        {
            if(instance == null)
            {
                instance = new AppleAuthenticator();
            }

            return instance;
        }

        public IAppleAuthManager appleAuthManager;
        public void Initialize(Action onnInitComplete = null, Action<bool> onHideunity = null)
        {
            if (AppleAuthManager.IsCurrentPlatformSupported)
            {
                Debug.Log("Apple login supported");
                // Creates a default JSON deserializer, to transform JSON Native responses to C# instances
                var deserializer = new PayloadDeserializer();
                // Creates an Apple Authentication manager with the deserializer
                appleAuthManager = new AppleAuthManager(deserializer);

                // If at any point we receive a credentials revoked notification, we delete the stored User ID, and go back to login
                appleAuthManager.SetCredentialsRevokedCallback(result =>
                {
                    FSG.iOSKeychain.Keychain.DeleteValue("AppleUserId");
                });

                string appleUserId = FSG.iOSKeychain.Keychain.GetValue("AppleUserId");
                if (appleUserId != "")
                {
                    CheckCredentialStatusForUserId(appleUserId, onnInitComplete, onHideunity);
                }
            }
            else
            {
                onHideunity?.Invoke(true);
                Debug.Log("Apple login not supported");
            }

        }
       public void UpdateAppleAuthManager()
       {
        // Updates the AppleAuthManager instance to execute
        // pending callbacks inside Unity's execution loop
            if (appleAuthManager != null)
            {
                appleAuthManager.Update();
            }
        }
       public void ClearCallbackAppleAuth()
       {
        // Clear the callback, and stop listening to notifications
            if (appleAuthManager != null)
            {
                appleAuthManager.SetCredentialsRevokedCallback(null);
            }
        }
        private void CheckCredentialStatusForUserId(string appleUserId, Action onnInitComplete, Action<bool> onHideunity)
        {
            // If there is an apple ID available, we should check the credential state
            AppleAuthenticator.GetInstance().appleAuthManager.GetCredentialState(
                appleUserId,
                state =>
                {
                    switch (state)
                    {
                        // If it's authorized, login with that user id
                        case CredentialState.Authorized:
                            onnInitComplete?.Invoke();
                            return;

                        // If it was revoked, or not found, we need a new sign in with apple attempt
                        // Discard previous apple user id
                        case CredentialState.Revoked:
                        case CredentialState.NotFound:
                            onHideunity?.Invoke(true);
                            FSG.iOSKeychain.Keychain.DeleteValue("AppleUserId");
                            return;
                    }
                },
                error =>
                {
                    onHideunity?.Invoke(true);
                    var authorizationErrorCode = error.GetAuthorizationErrorCode();
                    //Debug.log("Error while trying to get credential state " + authorizationErrorCode.ToString() + " " + error.ToString());
                });
        }
    public void OnLoginApple(Action<IAppleIDCredential> onCompleteCallBack, Action<IAppleError> errorCallBack)
    {

      
        string appleUserId = "";
        appleUserId = FSG.iOSKeychain.Keychain.GetValue("AppleUserId");
        DataUtils.Log("APple User Id " + appleUserId);
        if (appleUserId == "")
        {

            var loginArgs = new AppleAuthLoginArgs(LoginOptions.IncludeEmail | LoginOptions.IncludeFullName);
            //var loginArgs = new AppleAuthLoginArgs();
            AppleAuthenticator.GetInstance().appleAuthManager.LoginWithAppleId(
                loginArgs,
                credential =>
                {
                    // If a sign in with apple succeeds, we should have obtained the credential with the user id, name, and email, save it
                    var appleIdCredential = credential as IAppleIDCredential;
                    DataUtils.Log("Apple Login Success with token " + appleIdCredential.IdentityToken.ToString());
                    FSG.iOSKeychain.Keychain.SetValue("AppleUserId", credential.User);
                    onCompleteCallBack?.Invoke(appleIdCredential);
                },
                error =>
                {
                    errorCallBack?.Invoke(error);
                });
        }
        else
        {
            var quickLoginArgs = new AppleAuthQuickLoginArgs();

                // Quick login should succeed if the credential was authorized before and not revoked
                AppleAuthenticator.GetInstance().appleAuthManager.QuickLogin(
                quickLoginArgs,
                credential =>
                {
                    // If it's an Apple credential, save the user ID, for later logins
                    var appleIdCredential = credential as IAppleIDCredential;
                    DataUtils.Log("Apple Login Success with token " + credential.User);
                    if (appleIdCredential != null)
                    {
                        FSG.iOSKeychain.Keychain.SetValue("AppleUserId", credential.User);
                    }
                    onCompleteCallBack?.Invoke(appleIdCredential);
                },
                error =>
                {
                    // If Quick Login fails, we should show the normal sign in with apple menu, to allow for a normal Sign In with apple
                    errorCallBack?.Invoke(error);
                });
        }

}
        private bool IsValidAppleToken(string inputToken)
        {
            string strRegex = @"^([0-9]{6}\.[0-9a-f]{32}\.[0-9]{4})$";

            Regex re = new Regex(strRegex);
            if (re.IsMatch(inputToken))
                return (true);
            else
                return (false);
        }
    }
#endif

#endif

}

