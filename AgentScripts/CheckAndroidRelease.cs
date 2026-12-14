using UnityEditor;

string keystorePass = PlayerSettings.Android.keystorePass;
string aliasPass = PlayerSettings.Android.keyaliasPass;

return
    "bundle=" + EditorUserBuildSettings.buildAppBundle
    + " exportProject=" + EditorUserBuildSettings.exportAsGoogleAndroidProject
    + " development=" + EditorUserBuildSettings.development
    + " keystoreSet=" + (!string.IsNullOrEmpty(keystorePass))
    + " aliasSet=" + (!string.IsNullOrEmpty(aliasPass))
    + " useCustomKeystore=" + PlayerSettings.Android.useCustomKeystore
    + " keystore=" + PlayerSettings.Android.keystoreName
    + " alias=" + PlayerSettings.Android.keyaliasName
    + " version=" + PlayerSettings.bundleVersion
    + " code=" + PlayerSettings.Android.bundleVersionCode
    + " package=" + PlayerSettings.GetApplicationIdentifier(BuildTargetGroup.Android)
    + " symbols=" + EditorUserBuildSettings.androidCreateSymbols;
