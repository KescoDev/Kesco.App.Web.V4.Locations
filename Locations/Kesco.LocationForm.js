if (parent != null) parent.$("#divLocationProgressBar").hide();

$(document).ready(function () {
    window.v4_save = function () {
        $("#btnSave").focus();
        cmdasync('cmd', 'Save');
    };
    $("#efNode_0").focus();
});

