<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SocketForm.aspx.cs" Inherits="Kesco.App.Web.V4.Locations.SocketForm" %>
<%@ Import Namespace="System.IO" %>
<%@ Register TagPrefix="v4control" Namespace="Kesco.Lib.Web.Controls.V4" Assembly="Controls.V4" %>
<%@ Register TagPrefix="v4dbselect" Namespace="Kesco.Lib.Web.DBSelect.V4" Assembly="DBSelect.V4" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link rel="stylesheet" type="text/css" href="Kesco.Locations.css" />
    <script src="Kesco.SocketForm.js" type="text/javascript"></script>
</head>
<body>
<%= RenderHeader() %>
<div class="v4formContainer">
    <div class="marginL">
        <div class="predicate_block">
            <div class="label"><%=Resx.GetString("Inv_lblSocket")%>:</div>
            <v4control:TextBox ID="efSocket" runat="server" Width="150px" IsRequired="True" NextControl="efWork"></v4control:TextBox>
        </div>

        <div class="predicate_block">
            <div class="label"><%=Resx.GetString("Inv_lblWorks")%>:</div>
            <v4control:CheckBox ID="efWork" runat="server" NextControl="efNote"></v4control:CheckBox>
        </div>
                      
        <div class="predicate_block">
            <div class="label"><%=Resx.GetString("Inv_lblMoveTo")%>:</div>
            <v4dbselect:DBSLocation ID="efLocation_New" runat="server" Width="380px" IsAlwaysAdvancedSearch="True" AutoSetSingleValue="True" CSSClass="aligned_control"/>
        </div>

        <div class="predicate_block">
            <div class="label"><%=Resx.GetString("Inv_lblConnected")%>:</div>
            <div style="display: inline-block; vertical-align: middle;">
                <%= RenderConnectedField(new StringWriter()) %>
            </div>
        </div>

        <div class="area_block">
            <div class="label"><%=Resx.GetString("Inv_lblNote")%>:</div>
            <v4control:TextArea ID="efNote" runat="server"  Width="400px" CSSClass="aligned_control" NextControl="btnSave"></v4control:TextArea>
        </div>

    </div>
</div>
<div class="v4pageFooter">
    <v4control:Changed ID="efChanged" runat="server"/>
</div>
</body>
</html>
