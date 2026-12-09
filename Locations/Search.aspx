<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Search.aspx.cs" Inherits="Kesco.App.Web.V4.Locations.Locations" %>

<%@ Register TagPrefix="csg" Namespace="Kesco.Lib.Web.Controls.V4.Grid" Assembly="Controls.V4" %>
<%@ Register TagPrefix="cstv" Namespace="Kesco.Lib.Web.Controls.V4.TreeView" Assembly="Controls.V4" %>
<%@ Register TagPrefix="v4control" Namespace="Kesco.Lib.Web.Controls.V4" Assembly="Controls.V4" %>
<%@ Register TagPrefix="uc" Namespace="Kesco.Lib.Web.Menu.Inventory.V4" Assembly="Menu.Inventory.V4" %>
<%@ Register TagPrefix="v4dbselect" Namespace="Kesco.Lib.Web.DBSelect.V4" Assembly="DBSelect.V4" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
	<title><%=Resx.GetString("Inv_lblLocationsAndSockets")%></title>
	<link rel="stylesheet" type="text/css" href="Kesco.Locations.css" />
	<script src="Kesco.Search.js" type="text/javascript"></script>

</head>
<body>
	<form id="mvcDialogResult" method="post">
		<input type="hidden" name="escaped" value="0" />
		<input type="hidden" name="control" value="" />
		<input type="hidden" name="multiReturn" value="" />
		<input type="hidden" name="value" value="" />
	</form>

	<uc:MainMenu runat="server"></uc:MainMenu>

	<div class="v4pageTitle"><%=Resx.GetString("Inv_lblLocationsAndSockets")%></div>
	<div class="v4formContainer">
		<div id="divMyTreeContainer" class="ui-widget-content">
			<cstv:TreeView runat="server" ID="tvLocation" />
		</div>

		<div id="divMyData" class="ui-widget-content">
			<div style="display: inline-block; width: 100%">
				<div id="divLocationInfo" class="v4Bold" style="margin-top: 10px; float: left;"></div>
				<div id="divLocationChanged" style="margin-top: 10px; float: right;">
					<v4control:Changed ID="efChanged" runat="server" />
				</div>
			</div>
			<div style="margin-top: 10px">
				<v4control:Button ID="btnSocketAdd" runat="server" Style="margin-top: 10px; display: none" />
			</div>
			<div id="divSockets" style="margin-top: 10px">
				<csg:Grid runat="server" ID="gridSockets" GridAutoSize="False" />
			</div>
			<div id="divNet">
				<csg:Grid runat="server" ID="gridNet" GridAutoSize="False" />
			</div>
			<div id="divSpecifications"></div>
			<div id="divPrinter" style="margin-top: 10px"></div>
			<div id="divTerritory" class="predicate_block" style="display: none; margin-top: 10px;">
				<div class="label"><%= Resx.GetString("Inv_lblTerritories") %>:</div>
				<v4dbselect:DBSTerritory ID="efTerritory" runat="server" Width="370px" CLID="88" IsAlwaysAdvancedSearch="True" IsAlwaysCreateEntity="False" IsRequired="False" CSSClass="aligned_control" OnChanged="efTerritory_OnChanged" />
			</div>
			<div id="divEmployees" style="margin-top: 10px">
				<csg:Grid runat="server" ID="gridEmployees" GridAutoSize="False" />
			</div>
			<div id="divEquipment">
				<csg:Grid runat="server" ID="gridEquipment" GridAutoSize="False" />
			</div>
			<div id="divPersonLocations" style="margin-top: 10px">
				<csg:Grid runat="server" ID="gridPersonLocations" GridAutoSize="False" />
			</div>
			<div id="lstorage"></div>
		</div>
	</div>

	<div id="divEditNode" style="display: none; padding: 2px 0 0 0; background: ActiveCaption">
		<div class="v4DivTable" id="divLocationProgressBar" style="display: none; height: 100%; position: absolute; width: 100%;">
			<div class="v4DivTableRow">
				<div class="v4DivTableCell">
					<img src="/styles/ProgressBar.gif" alt="wait" /><br />
					<%= Resx.GetString("lblWait") %>...
				</div>
			</div>
		</div>
		<div id="divLocationFrame">
			<iframe id="ifrLocation" style="width: 100%;" noresize></iframe>
		</div>
	</div>

</body>

<script type="text/javascript">

	$("#divMyTreeContainer").resizable({ handles: 'e' });

	$(document).ready(function () {

		$(window).resize();
		v4_setResizableInDialog();

		/* Умещаем дерево в пределах окна, в зависимости от высоты других элементов (второй параметр), при готовности страницы и при изменении размеров окна */
		v4_treeViewHandleResize('tvLocation');
		SetDataSize();

		$(window).resize(function () {
			v4_treeViewHandleResize('tvLocation');
			SetDataSize();
		});



	});

	function SetDataSize() {
		var hDivData = $(window).height() - 72;
		$('#divMyData').css({ 'height': hDivData + 'px' });
	}
</script>


</html>
