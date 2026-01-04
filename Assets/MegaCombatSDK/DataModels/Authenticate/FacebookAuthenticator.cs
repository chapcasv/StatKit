/// To-do list
///1. Import Facebook SDK
///2. Create new project in Facebook Developer, use generated SHA1 key by computer fill to Android platform basic setting (A)
///3. Navigate to Unity/Menu/Facebook, fill appname, facebook app id, client token
///4. After upload aab on google play console, use generated SHA1 key by google then replace to A.
///5. Folow to single step for IOS setup: https://learn.microsoft.com/en-us/gaming/playfab/features/authentication/platform-specific-authentication/facebook-unity
///6. https://developers.facebook.com/docs/unity/examples/#express-login
///
namespace MCP.Authenticate
{

#if ENABLE_FACEBOOK_SIGNIN
using Facebook.Unity;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class FacebookAuthenticator
{
    public static void Initialize(Action onnInitComplete = null, Action<bool> onHideunity = null)
    {
        Debug.Log("Initializing Facebook...");
        if (!FB.IsInitialized)
        {
            // This call is required before any other calls to the Facebook API. We pass in the callback to be invoked once initialization is finished
            FB.Init(() => { OnFacebookInitialized(); onnInitComplete?.Invoke(); }, (isUnityShown) => { onHideunity?.Invoke(isUnityShown); });
        }
        else
        {
            // Already initialized, signal an app activation App Event
            FB.ActivateApp();
        }
        

    }

    private static void OnFacebookInitialized()
    {
        if (FB.IsInitialized)
        {
            // Signal an app activation App Event
            FB.ActivateApp();
            // Continue with Facebook SDK
            FB.Mobile.SetAdvertiserTrackingEnabled(true);
        }
        else
        {
            Debug.Log("Failed to Initialize the Facebook SDK");
        }
    }

    public static void LoginFacebook(IEnumerable<string> permissions,
        Action<ILoginResult> onLoginCompleteAction = null, Action<ILoginResult> onLoginFailedAction = null, Action onLoginCancelleddAction = null)
    {
        if (!FB.IsInitialized)
        {
            Initialize(() =>
            {
                FB.LogInWithReadPermissions(permissions, (loginResult) =>
                {
                    HandleLoginResult(loginResult, onLoginCompleteAction, onLoginFailedAction, onLoginCancelleddAction);
                });
            });
        }
        else
        {
            FB.LogInWithReadPermissions(permissions, (loginResult) =>
            {
                HandleLoginResult(loginResult, onLoginCompleteAction, onLoginFailedAction, onLoginCancelleddAction);
            });
        }
    }
    public static void LoginFacebookSilently(IEnumerable<string> permissions, Action<ILoginResult> onLoginCompleteAction = null, Action<ILoginResult> onLoginFailedAction = null, Action onLoginCancelleddAction = null)
    {
        if (!FB.IsInitialized)
        {
            Initialize(() =>
            {
                FB.Android.RetrieveLoginStatus((loginResult) =>
                {
                    HandleLoginResult(loginResult, onLoginCompleteAction, onLoginFailedAction, onLoginCancelleddAction);
                });
            });
        }
        else
        {
            FB.Android.RetrieveLoginStatus((loginResult) =>
            {
                HandleLoginResult(loginResult, onLoginCompleteAction, onLoginFailedAction, onLoginCancelleddAction);
            });
        }
        
    }
    private static void HandleLoginResult(ILoginResult result, Action<ILoginResult> onLoginCompleteAction = null, Action<ILoginResult> onLoginFailedAction = null, Action onLoginCancelleddAction = null)
    {
        // If result has no errors, it means we have authenticated in Facebook successfully
        if (result != null && !string.IsNullOrEmpty(result.Error))
        {
            // If Facebook authentication failed, we stop the cycle with the message
            Debug.LogError("Facebook Login Failed: " + result.Error + "\n" + result.RawResult);
            onLoginFailedAction?.Invoke(result);
        }
        else
        {
            if (result.Cancelled)
            {
                Debug.Log("Facebook Login Cancelled");
                onLoginCancelleddAction?.Invoke();
            }
            else
            {
                if (!FB.IsLoggedIn)
                {
                    Debug.LogError("Facebook Login Failed - Unknown reason");
                    onLoginFailedAction?.Invoke(result);
                }
                else
                {
                    Debug.Log("Facebook Auth Complete! Access Token: " + AccessToken.CurrentAccessToken.TokenString);
                    onLoginCompleteAction?.Invoke(result);
                }
            }

        }
    }

    public static void Logout()
    {
        FB.LogOut();
    }
}
#endif
}