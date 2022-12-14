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

//---------------------------------------------------------//


// Check if an input from the Grid to Play is checked or not and sendback the input state with his value
function GetCheckBoxState(element) {

    let tabInfo = [];

    if (element.checked == true) {
        tabInfo.push(element.value, "checked")
    }
    else if (element.checked == false)
    {
        tabInfo.push(element.value, "unchecked")
    }

    // Check if the stored method is rendered
    if (PlayGridComponent) {
        PlayGridComponent.invokeMethodAsync('AddOrRemoveNumbers', tabInfo);
    }
}


// Deselect all inputs from the grid and invoke a C# method to clear all numbers from the list
function ResetTheGrid() {

    let gridCheckBox = window.document.querySelectorAll("input[name=gridCheckBox]")
    let playButton = window.document.getElementById("playButton")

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

    let playButton = window.document.getElementById("playButton")
    let gridCheckBox = window.document.querySelectorAll("input[name=gridCheckBox]")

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
    let playButton = window.document.getElementById("playButton")
    let gridCheckBox = window.document.querySelectorAll("input[name=gridCheckBox]")

    gridCheckBox.forEach(function (element) {
        element.disabled = false;
    })
    playButton.disabled = true;
}


// Hide the Grid, the Play Button and the Reset Button when the timer is at 1min
function DisablePlayButtonWhenTimerIsAtOneMin() {
    let resetButton = window.document.getElementById("resetButton")
    let playButton = window.document.getElementById("playButton")
    let grid = window.document.getElementById("grid")

    grid.style.visibility = "hidden";
    playButton.style.visibility = "hidden";
    resetButton.style.visibility = "hidden";
};

// Enabled the Grid, the Play Button and the Reset Button when the timer is at 5min
function EnablePlayButtonWhenTimerIsAtOneMin() {
    let resetButton = window.document.getElementById("resetButton")
    let playButton = window.document.getElementById("playButton")
    let grid = window.document.getElementById("grid")

    grid.style.visibility = "visible";
    playButton.style.visibility = "visible";
    resetButton.style.visibility = "visible";
};





// Test function
function writeToConsole(number, state) {
    console.log(number , state);
}




