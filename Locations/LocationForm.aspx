<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="LocationForm.aspx.cs" Inherits="Kesco.App.Web.V4.Locations.LocationForm" %>
<%@ Register TagPrefix="v4control" Namespace="Kesco.Lib.Web.Controls.V4" Assembly="Controls.V4" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link rel="stylesheet" type="text/css" href="Kesco.Locations.css" />
    <script src="Kesco.LocationForm.js" type="text/javascript"></script>
</head>
<body>
<%= RenderHeader() %>
<div class="v4formContainer">
    <div class="marginL">
        <div class="predicate_block">
            <v4control:Div runat="server" ID="divLocationPatch"></v4control:Div>
        </div>
        <div class="predicate_block">
            <div class="label"><%=Resx.GetString("Inv_lblLocation")%>:</div>
            <v4control:TextBox ID="efNode" runat="server" Width="400px" MaxLength="50" NextControl="btnSave"></v4control:TextBox>
        </div>
       
    </div>
</div>
<div class="v4pageFooter">
    <v4control:Changed ID="efChanged" runat="server"/>
</div>
</body>
</html>
