window.PlaySound = (elementName) => {
   document.getElementById(elementName).play();
}

window.PlaySoundWithCallBack = (elementName, dotNetObject, voiceMail, callBackMethod) => {
    document.getElementById(elementName).play();
    dotNetObject.invokeMethodAsync(callBackMethod, voiceMail);
}

window.PauseSound = (elementName) => {
    document.getElementById(elementName).pause();
}

window.IsPlaying = (elementName) => {
    return !document.getElementById(elementName).paused;
}

window.StopSound = (elementName) => {
    document.getElementById(elementName).pause();
    document.getElementById(elementName).currentTime = 0;
}