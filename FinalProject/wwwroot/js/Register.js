function validateForm() {

    var res = true;

    res = userNameVal() && res;
    res = firstNameVal() && res;
    res = lastNameVal() && res;
    res = passwordVal() && res;
    res = confirmFun() && res;
    res = confirmemail() && res;
    //res = confirmPhone() && res;
    res = confirmCity() && res;

    return res;

}
function userNameVal() {
    var userName = document.getElementById("userName").value;
    var msgBox = document.getElementById("userNameMsg");
    if (userName.length < 2) {
        msgBox.innerHTML = "User name too short";
        return false;
    }
    msgBox.innerHTML = "";
    return true;
}
function firstNameVal() {
    var firstName = document.getElementById("firstName").value;
    var msgBox = document.getElementById("firstNameMsg");
    if (firstName.length <= 2) {
        msgBox.innerHTML = "First name is too short";
        return false;
    }

    msgBox.innerHTML = "";
    return true;
}
function lastNameVal() {
    var lastName = document.getElementById("lastName").value;
    var msgBox = document.getElementById("lastNameMsg");
    if (lastName.length <= 2) {
        msgBox.innerHTML = "Last name is too short";
        return false;
    }

    msgBox.innerHTML = "";
    return true;
}
function passwordVal() {
    var pass = document.getElementById("password").value;
    var msgBox = document.getElementById("passwordMsg");
    if (pass.length < 7) {
        msgBox.innerHTML = "password must contain at least 7 charactes";
        return false;
    }
    var specialChar = /[@!#$%^&*()-+]/; //regular Expretion
    if (!specialChar.test(pass)) {
        msgBox.innerHTML = "password must contain one special char";
        return false;
    }
    msgBox.innerHTML = "";
    return true;
}

function confirmFun() {
    var pass = document.getElementById("password").value;
    var confirm = document.getElementById("confirm").value;
    var msgBox = document.getElementById("confirmMsg");

    if (pass != confirm) {
        msgBox.innerHTML = "confirm password doesn't match password";
        return false;
    }
    msgBox.innerHTML = "";
    return true;
}
function confirmCity() {
    if (city.selectedIndex == 0) {
        msgCity.innerHTML = "You must choose city";
        return false;
    }
    msgCity.innerHTML = "";
    return true;
}

function confirmemail() {
    var email = document.getElementById("email").value;
    var msgBox = document.getElementById("emailMsg");

    if (email.indexOf('@') == -1) {
        msgBox.innerHTML = "Must have @.";
        return false;
    }
    if (email.indexOf('.') == -1) {
        msgBox.innerHTML = "Must have dot.";
        return false;
    }
    if ((email.indexOf('@') > email.indexOf('.'))) {
        msgBox.innerHTML = "Must have the dot after the @.";
        return false;
    }

    msgBox.innerHTML = "";
    return true;

}

function confirmPhone() {
    var phone = document.getElementById("phone").value;
    var msgBox = document.getElementById("phoneMsg");

    if (phone.length < 10) {
        msgBox.innerHTML = "Must have atleast 10 numbers";
        return false;
    }
    if (phone[0] != 0) {
        msgBox.innerHTML = "Must start with 0.";






        return false;
    }

    msgBox.innerHTML = "";
    return true;

}