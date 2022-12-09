function getTitle() {
    return window.document.title;
}



//-----------------------------------------------------------------------//
//------------------------Component [GridToPlay]-------------------------//
//-----------------------------------------------------------------------//



//------Store variables to be used to call C# methods------//

var PlayGridComponent

window.storePlayGridComponent = (ref) => {
    if (ref) {
        PlayGridComponent = ref;
    }
};

//--------------------//

var PlayGridComponentResetGrid

window.storePlayGridComponentResetGrid = (ref) => {
    if (ref) {
        PlayGridComponentResetGrid = ref;
    }
};

//--------------------//

var CounterClockComponentUpdateTimer

window.storeCounterClockComponentUpdateTimer = (ref) => {
    if (ref) {
        CounterClockComponentUpdateTimer = ref;
    }
};

//---------------------------------------------------------//


// Check if an input from the Grid to Play is checked or not and sendback the input state with his value
function GetCheckBoxState(element) {

    var tabInfo = [];

    if (element.checked == true) {
        console.log("checked")
        tabInfo.push(element.value, "checked")
        console.log(tabInfo)
    }
    else if (element.checked == false)
    {
        console.log("unchecked")
        tabInfo.push(element.value, "unchecked")
        console.log(tabInfo)
    }

    // Check if the stored method is rendered
    if (PlayGridComponent) {
        PlayGridComponent.invokeMethodAsync('AddOrRemoveNumbers', tabInfo);
    }
}


// Deselect all inputs from the grid and invoke a C# method to clear all numbers from the list
function ResetTheGrid() {

    var gridCheckBox = window.document.querySelectorAll("input[name=gridCheckBox]")
    var playButton = window.document.getElementById("playButton")

    gridCheckBox.forEach(function (element) {
        element.disabled = false;
        element.checked = false;
    })
    playButton.disabled = true;
        
    // Check if the stored method is rendered
    if (PlayGridComponentResetGrid) {
        PlayGridComponentResetGrid.invokeMethodAsync('ResetTheGrid');
    }

}


// Disable checkbox for all NonChoosen numbers when 6 numbers are selected
function DisableAllCheckboxExceptChoosenNumbers(choosenNumbers) {

    console.log(choosenNumbers);
    var playButton = window.document.getElementById("playButton")
    var gridCheckBox = window.document.querySelectorAll("input[name=gridCheckBox]")
    console.log(gridCheckBox);

    gridCheckBox.forEach(function (element) {
        if (choosenNumbers.includes(parseInt(element.id))) {
            element.disabled = false;
        }
        else {
            element.disabled = true;
        }
        playButton.disabled = false;
    })
}


// Enable all checkbox when deselecting one choosen number
function EnableAllCheckbox() {
    var playButton = window.document.getElementById("playButton")
    var gridCheckBox = window.document.querySelectorAll("input[name=gridCheckBox]")

    gridCheckBox.forEach(function (element) {
        element.disabled = false;
    })
    playButton.disabled = true;
}




//-------------------------Timer-Function-------------------------------//


function UpdateTimerToTheClient(tab) {
    if (CounterClockComponentUpdateTimer) {
        CounterClockComponentUpdateTimer.invokeMethodAsync('UpdateTimer', tab)
    }
}










// Test function
function writeToConsole(number, state) {
    console.log(number , state);
}




