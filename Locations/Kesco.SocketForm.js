$(window).resize(function () {
    setControlResize();
});

function setControlResize() {
    $('#efNote_0').height($(window).height() - 180);
    $('#efNote_0').width($(window).width() - 140);
};

$(document).ready(function () {
    window.v4_save = function () {
        $("#btnSave").focus();
        cmdasync('cmd', 'Save');
    };
    setControlResize();
    $("#efSocket_0").focus();

});

function Refresh() {
    socket_net_Records_Refresh();
}

function socket_net_Records_Refresh() {
    cmdasync("cmd", "SocketAndNetRefresh");
}

