window.PlaySound = (elementName) => {
    document.getElementById(elementName).play();
}

window.PauseSound = (elementName) => {
    document.getElementById(elementName).pause();
}

window.StopSound = (elementName) => {
    document.getElementById(elementName).pause();
    document.getElementById(elementName).currentTime = 0;
}