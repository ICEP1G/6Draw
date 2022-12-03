function getTitle() {
    return window.document.title;
}


var PlayGridComponent

// Store variable to be used to call a C# method
window.storePlayGridComponent = (ref) => {
    if (ref) {
        PlayGridComponent = ref;
    }
};

// Check if an input from the Grid to Play is checked or not and sendback the input state with his value
function GetCheckBoxState(element) {

    var tabInfo = [];
    /*var lol = "moulmel"*/

    if (element.checked == true) {
        console.log("good")
        tabInfo.push(element.value, "checked")
        console.log(tabInfo)
    }
    else if (element.checked == false)
    {
        console.log("not good")
        tabInfo.push(element.value, "unChecked")
        console.log(tabInfo)
    }


    if (PlayGridComponent) {
        PlayGridComponent.invokeMethodAsync('AddOrRemoveNumbers', tabInfo);
    }

}


// Test function
function writeToConsole(number, state) {
    console.log(number , state);
}




//var gridCheckBox = window.document.querySelector("input[name=gridCheckBox]");

//gridCheckBox.addEventListener('change', function () {
//    if (this.checked) {

//    }

//});