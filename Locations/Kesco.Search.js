//Глобальные переменные должны быть инициализированы во время загрузки страницы, обычно в методе Page_Load()
var callbackUrl;
var control;
var multiReturn;

var mvc = 0;
var domain = '';

function socket_delete(id) {
    cmd("cmd", "SocketDelete", "SocketId", id);
}

var socket_Array = new Array();

function ShowUsers(id) {
    $('#img_'+id).attr('title','load...');
    window.setTimeout(function () { cmdasync('cmd', 'RenderUserCount', 'id', id); }, 10);
}

function location_edit(titleForm, id, treeviewId) {
    TreeView_dialogShow(titleForm, idp, id, 0, treeviewId);
}

function location_add(titleForm, id, treeviewId) {
    TreeView_dialogShow(titleForm, idp, 0, id, treeviewId);
}
// -------------------------------------------------------------------------------------------------------
var location_pageId, location_Id, parent_Id;
TreeView_dialogShow.form = null;
var TreeView_ifrIsLoaded = false;
function TreeView_dialogShow(titleForm, pageId, locationId, parentId, treeviewid) {
    if (titleForm && titleForm != "") title = titleForm;

    if (pageId && pageId != "" && locationId && locationId != "") {
        location_pageId = pageId;
        location_Id = locationId;
        parent_Id = parentId;
    } else {
        location_pageId = pageId;
        location_Id = 0;
        parent_Id = parentId;
    }

    var idContainer = "divEditNode";
    var idFrame = "ifrLocation";

    var width = 555; var height = 191;

    if (null == TreeView_dialogShow.form) {
        var onOpen = function () {
            if (!TreeView_ifrIsLoaded) {
                $("#" + idFrame).attr('src', "LocationForm.aspx?idpp=" + location_pageId + "&id=" + location_Id + "&treeviewid=" + treeviewid + "&parentid=" + parent_Id);
                TreeView_ifrIsLoaded = true;
            }
        };
        var onClose = function () { location_Records_Close(null, 0); };
        var buttons = null;

        TreeView_dialogShow.form = v4_dialog(idContainer, $("#" + idContainer), title, width, height, onOpen, onClose, buttons);
    }

    $("#" + idContainer).dialog("option", "title", title);

    $("#" + idContainer).dialog({
        resize: function (event, ui) {
            v4_setDialogFrameSize(idFrame, idContainer);
        }
    });

    TreeView_dialogShow.form.dialog("open");
    v4_setDialogFrameSize(idFrame, idContainer);

    $("#divLocationProgressBar").show();
}

function location_Records_Close(ifrIdp) {

    if (null == TreeView_dialogShow.form) return;
    if (ifrIdp == null) {
        var location_idp = $("#ifrLocation")[0].contentWindow.idp;
        v4_closeIFrameSrc("ifrLocation", location_idp);
    }

    TreeView_dialogShow.form.dialog("close");
    TreeView_dialogShow.form = null;
    TreeView_ifrIsLoaded = false;
}

function location_Records_Save(isnew) {
    cmdasync("cmd", "LocationRefresh", "IsNew", isnew);
}

// -------------------------------------------------------------------------------------------------------

function socket_Records_Save(isnew, id) {
    cmdasync("cmd", "SocketSave", "IsNew", isnew, "Id", id);
}

function Refresh() {
    socket_net_Records_Refresh();
}

function socket_Records_Refresh() {
    cmdasync("cmd", "SocketRefresh");
}

function socket_net_Records_Refresh() {
    cmdasync("cmd", "SocketAndNetRefresh");
}

function ChangeShowCloseLocation()
{
    v4_reloadNode('tvLocation', '0');
}

function tabActivate(n) {
    $("#tabs").tabs({ active: n });
}

function _return(id, name) {
    v4_returnValue(id, name);
}

$(document).ready(function () {
    window.v4_insert = function () {
        $("#btnSocketAdd").focus();
        cmd('cmd', 'SocketAdd');
    };
});


// -------------------------------------------------------------------------------------------------------
