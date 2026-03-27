<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="alta_campos.aspx.cs" Inherits="test_kisam.aspx.alta_campos" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
    <link rel="stylesheet" type="text/css" href="../css/estilo_popup2.css"  />
    <style type="text/css">
    body
    {
        font-family:Arial;
        font-size:medium;
        color:white;
    }
    </style>
    <script type="text/javascript" src="../js/jquery.min.js"></script>
     <script type="text/javascript" src="../js/plugin_popup.js"></script>  
     <script type="text/javascript">
         var x, boton;
         x = $(document);
         x.ready(def_eventos);

         function def_eventos() {
             $("#cmd").val("nuevo");
             otravez();
             $("#gv").attr("style", "border-collapse:collapse;");
             $("[id^='gv_nek0']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:600px;");
             $("[id^='gv_nek1']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:100px;");
             $("#larow").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#380865;color:#FFFFFF");
             $("#encab0").attr("style", "font-size:15px;background-color:#FFFFFF;color:#FFFFFF");
             $("[class^='hor']").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;color:#000000");
             $("[class^='hor']").hover(estilo1, estilo2);
             $("#encab0").attr("style", "font-size:15px;background-color:#FFFFFF;color:#FFFFFF");

             $("#pan1").attr("width", (((screen.width) * 60) / 100));
             $("#pan1").attr("height", ((screen.height * 40) / 100));

             $("[id^='pop']").hover(po1, po2);
             $("[class^='hor']").contextMenu({ menu: 'myMenu' }, function (action, el, pos) {
                 switch (action) {
                     //case "New": break;
                     case "Editar": $("#cmd").val("editar"); editar($.trim($(el).children(":eq(0)").text()), $.trim($(el).children(":eq(1)").text())); break;
                     case "Delete": $("#cmd").val("borrar"); $("#rcampos").val($.trim($(el).children(":eq(0)").text())); $("#rtipos").val($.trim($(el).children(":eq(1)").text())); document.forms[0].submit(); break;
                     case "quit": break;
                 }
             }
             );
         }

         function act_boton() {
             $("#cmd").val("grabar");
             document.forms[0].submit();
         }

         function enviar() {

             if ($("#cmd").val() == "nuevo") {
                 if ($.trim($("#hcampos").val()) == "") {
                     $("#hcampos").val($("#t10").val());
                     $("#htipos").val($("#t20").val());
                 }
                 else {
                     $("#hcampos").val($("#hcampos").val() + "," + $("#t10").val());
                     $("#htipos").val($("#htipos").val() + "," + $("#t20").val());
                 }

                 if (($.trim($("#hcampos").val()) == "") || ($.trim($("#htipos").val()) == "")) {
                     alert("El dato campo y tipo son requeridos.");
                     return;
                 }
             }
             else if ($("#cmd").val() == "editar") {
                 $("#ecampos").val($("#t10").val());
                 $("#etipos").val($("#t20").val());
             }

             document.forms[0].submit();
         }

         function editar(r1, r2) {
             $("#t10").val(r1);
             $("#t20").val(r2);
             $("#rcampos").val(r1);
             $("#rtipos").val(r2);
         }

         function estilo1() {
             $("#" + $(this).attr("id")).attr("style", "font-size:15px;font-weight: bold;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#DBBCF8;color:#000000;cursor:pointer;");
         }

         function estilo2() {
             $("#" + $(this).attr("id")).attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;color:#000000;cursor:default;");
         }

         function po1() {
             var id = $(this).attr("id");
             switch (id) {
                 case "pop1": $("#" + id).attr("src", "../img/3b.png"); break;
                 case "pop2": $("#" + id).attr("src", "../img/7b.png"); break;
                 case "pop3": $("#" + id).attr("src", "../img/4b.png"); break;
             }
             $("#" + id).animate({ opacity: 1.0 }, 500);
         }

         function po2() {
             var id = $(this).attr("id");
             switch (id) {
                 case "pop1": $("#" + id).attr("src", "../img/3a.png"); break;
                 case "pop2": $("#" + id).attr("src", "../img/7a.png"); break;
                 case "pop3": $("#" + id).attr("src", "../img/4a.png"); break;
             }
             $("#" + id).animate({ opacity: 0.3 }, 500);
             $("#" + id).attr("style", "-ms-filter:'progid:DXImageTransform.Microsoft.Alpha(Opacity=30)';filter: alpha(opacity=30);-moz-opacity:0.3;-khtml-opacity: 0.3;opacity: 0.3;");
         }

         function otravez() {
             var i;

             i = 0;
             $("#gv tr").each(function () {
                 if (i > 0) {
                     $(this).attr("id", "index_" + i);
                     $(this).attr("class", "hor" + i);
                     $(this).children(":first").attr("id", "ver" + i);
                 }
                 else {
                     $(this).attr("id", "encab0");
                 }
                 i++;
             }
             );
         }


     </script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:HiddenField ID="cmd" runat="server" />
        <asp:HiddenField ID="hids" runat="server" />
        <asp:HiddenField ID="hagencia" runat="server" />
        <asp:HiddenField ID="hindice" runat="server" />
        <asp:HiddenField ID="hnombre" runat="server" />
        <asp:HiddenField ID="hcampos" runat="server" />
        <asp:HiddenField ID="htipos" runat="server" />
        <asp:HiddenField ID="rcampos" runat="server" />
        <asp:HiddenField ID="rtipos" runat="server" />
        <asp:HiddenField ID="ecampos" runat="server" />
        <asp:HiddenField ID="etipos" runat="server" />
        <center>

        <asp:Panel ID="todo" runat="server">
        <table>
         <tr>
         <td align="right">Agencia:</td>
         <td><asp:DropDownList ID="ddl1" runat="server" AutoPostBack="false"></asp:DropDownList></td>
         </tr>
         <tr>
         <td align="right">Índice:</td>
         <td><asp:TextBox ID="t1" runat="server" Width="30px" MaxLength="3"></asp:TextBox></td>
         </tr>
         <tr>
         <td align="right">Nombre Tabla:</td>
         <td><asp:TextBox ID="t2" runat="server" Width="300px" MaxLength="50"></asp:TextBox></td>
         </tr> 
         <tr>
         <td colspan="2">
         <center>
         <br />
         <table cellspacing="1" id="latabla" style="border-collapse:collapse;">
	      <tr id="larow">
          <th align="left" width="605">Campo</th>
          <th align="left" width="105">Tipo</th>
		  </tr>          </table> 
         <asp:Panel ID="pan1" runat="server">
         <asp:GridView ID="gv" runat="server" GridLines="None" onrowdatabound="data_enlace"></asp:GridView>
         </asp:Panel>
         <br />
         <table>
         <tr>
         <td align="right">Campo:</td>
         <td><asp:TextBox ID="t10" runat="server" Width="300px"></asp:TextBox></td>
         </tr>
         <tr>
         <td align="right">Tipo:</td>
         <td><asp:TextBox ID="t20" runat="server" Width="300px"></asp:TextBox></td>
         </tr>   
         </table><br />
         <input id="boton3" type="button" value="Agregar/Editar Campo" onclick="enviar();" />         
         </center>
         </td>
         </tr>
         </table><br /><br />
         <input id="boton2" value="EDITAR REGISTRO" type="button" onclick="act_boton();" />
         </asp:Panel>
         </center>

         <ul id="myMenu" class="contextMenu">
			<!-- <li class="New"><a href="#New"><img id="pop1" src="../img/3a.png" border="0" alt="" /></a></li> -->
            <li class="Editar"><a href="#Editar"><img id="pop2" src="../img/7a.png" border="0" alt="" /></a></li>
            <li class="Delete"><a href="#Delete"><img id="pop3" src="../img/4a.png" border="0" alt="" /></a></li>
		</ul>
    </form>
</body>
</html>
