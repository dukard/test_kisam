<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="manager.aspx.cs" Inherits="test_kisam.aspx.manager" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
    <link rel='stylesheet' type="text/css" href='../css/estilo1.css' />
    <link rel="stylesheet" type="text/css" href="../css/estilo_popup2.css"  />
    <style type="text/css">
    body
    {
        font-family:Arial;
        font-size:smaller;
    }

     #detalle{
display:none;
-webkit-border-radius:8px;
-moz-border-radius:8px;
border-radius:8px;
position:absolute !important;
z-index:101;
}

    #equis3{
display:inline-block;
position:relative;
left:1225px;
bottom:810px;
margin-left: 120px;
}

    .close:hover
 {
    cursor: pointer;
 }

    .reveal-modal-bg {
position: fixed;
height: 100%;
width: 100%;
z-index: 100;
display: none;
top: 0;
left: 0;
}
    </style>
    <script type="text/javascript" src="../js/jquery.min.js"></script>
    <script type="text/javascript" src="../js/jquery.reveal.js"></script>
    <script type="text/javascript" src="../js/plugin_popup.js"></script>  
    <script type="text/javascript">
        var x, boton;
        x = $(document);
        x.ready(def_eventos);

        function def_eventos() {
            otravez();
            //$("#fotos").hide();
            //$("[class^='pict']").attr("style", "cursor:pointer;");
            //$("[class^='pict']").click(clic_ima);
            $("#gv").attr("style", "border-collapse:collapse;");
            $("[id^='gv_nek0']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:40px;");
            $("[id^='gv_nek1']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:100px;");
            $("[id^='gv_nek2']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:50px;");
            $("[id^='gv_nek3']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:400px;");
            $("[id^='gv_nek4']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:400px;");
            $("[id^='gv_nek5']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:400px;");
            $("#larow").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#380865;color:#FFFFFF");
            $("#encab0").attr("style", "font-size:15px;background-color:#FFFFFF;color:#FFFFFF");
            $("[class^='hor']").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;");
            $("[class^='hor']").hover(estilo1, estilo2);
            $("#encab0").attr("style", "font-size:15px;background-color:#FFFFFF;color:#FFFFFF");
                        
            $("#pan4").attr("width", (((screen.width) * 95) / 100));
            $("#pan4").attr("height", ((screen.height * 80) / 100));

            $("#recargar").click(function () {
                $("#cmd").val("");
                document.forms[0].submit();

            });
            $("#equis3").click(function () {
                $("#cmd").val("");
                document.forms[0].submit();

            });
            $("[id^='pop']").hover(po1, po2);
            $("[class^='hor']").contextMenu({ menu: 'myMenu' }, function (action, el, pos) {
                switch (action) {
                    case "New": $("#pan4").hide(); nuevo(); break;
                    case "Editar": $("#ids").val($.trim($(el).children(":eq(0)").text())); editar($.trim($(el).children(":eq(0)").text()), $.trim($(el).children(":eq(1)").text()), $.trim($(el).children(":eq(2)").text()), $.trim($(el).children(":eq(3)").text()), $.trim($(el).children(":eq(4)").text()), $.trim($(el).children(":eq(5)").text())); break;
                    case "Delete": $("#ids").val($.trim($(el).children(":eq(0)").text())); $("#cmd").val("borrar"); document.forms[0].submit(); break;
                    case "quit": break;
                }
            }
            );
            if ($("#cmd").val() == "") $("#snuevo").hide();
            else {
                switch ($("#cmd").val()) {
                    case "nuevo": $("#boton2").attr("value", "agregar"); break;
                    case "editar": $("#boton2").attr("value", "Editar"); break;
                }
            }
        }

        function nuevo() {
            $("#boton").hide();
            $("#press").val("ok");
            $("#snuevo").show();
            $("#t1").val("");
            $("#t2").val("");
            $("#boton2").attr("value", "Agregar");
        }

        function editar(r0, r1, r2, r3,r4,r5) {
            $('#laventana').attr('src', 'alta_campos.aspx?ids=' + r0 + '&agencia=' + r1 + "&indice=" + r2 + "&nombre=" + r3 + "&campos=" + r4 + "&tipos=" + r5);
            revelar();
            /*alert($("#ddl1").val());
            $("#boton").hide();
            $("#snuevo").show();
            $("#boton2").attr("value", "Editar");
            $("#t1").val(r1);
            $("#t2").val(r2);*/
        }

        function revelar() {
            $('#detalle').reveal({
                animation: 'fade',
                animationspeed: 600,
                closeonbackgroundclick: true,
                dismissmodalclass: 'close'
            });
        }

        function act_boton() {
            switch ($("#boton2").attr("value")) {
                case "Agregar": if (chekeo()) { return; } $("#cmd").val("nuevo"); break;
                case "Editar": if (chekeo()) { return; } $("#cmd").val("editar"); break;
            }
            document.forms[0].submit();
        }

        function chekeo() {
            if ($.trim($("#t1").val()) == "" || $.trim($("#t2").val()) == "") { alert("Los campos son requeridos."); return true; }
            if (chk_int($.trim($("#t1").val()))) { alert("Indice:  sólo numero entero."); return true; }
            /*if (!($.trim($("#t4").val()) == "")) {
                if (chk_int($.trim($("#t4").val()))) { alert("Valor:  sólo numero entero."); return true; }
            }*/
            return false;
        }

        function chk_int(valor) {
            var n, num;
            for (n = 0; n < valor.length; n++) {
                num = valor.charCodeAt(n);
                if (!((num > 47) && (num < 58))) return true;
            }

            return false;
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

        function estilo1() {
            $("#" + $(this).attr("id")).attr("style", "font-size:15px;font-weight: bold;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#DBBCF8;cursor:pointer;");
        }

        function estilo2() {
            $("#" + $(this).attr("id")).attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;cursor:default;");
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

        /*
        function show_images(ansina) {
            boton = ansina;
            $("#todo").hide();
            $("#fotos").show();
        }

        function clic_ima() {
            if (boton == 0) {
                $("#fot1").val($(this).attr('id'));
                $("#t5").val($(this).attr('id'));
            }
            else {
                $("#fot2").val($(this).attr('id'));
                $("#t6").val($(this).attr('id'));
            }

            $("#todo").show();
            $("#fotos").hide();
        }*/

    </script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:HiddenField ID="cmd" runat="server" />
        <asp:HiddenField ID="ids" runat="server" />
        <asp:HiddenField ID="press" runat="server" />
        <div id="todo">            
            <center>
            <div id='detalle'>
             <div id='equis3'><img class='close' src='../img/equis2.png' alt='' /></div>             
             <div style="width:1200px;height:855px;margin-left: 0px;padding:15px 15px 15px 15px;background-color: rgba(139,0,139,0.8)" class="bordo2">
                <center><iframe id="laventana" src="" width="1155" height="825" frameborder="0" class="bordo1"></iframe></center>
            </div>
            </div>
            </center>
          <asp:Panel ID="pan4" runat="server">
          <center>
          <table>
          <tr valing="top">
          <td>
          <table cellspacing="1" id="latabla" style="border-collapse:collapse;">
	      <tr id="larow">
          <th align="left" width="45">Id</th>
          <th align="left" width="105">Agencia</th>
          <th align="left" width="55">Indice</th>
          <th align="left" width="405">Nombre Tabla</th>
          <th align="left" width="405">Campos</th>
          <th align="left" width="405">Tipos</th>
		  </tr>          </table>       
          <asp:Panel ID="pan1" runat="server">
             <asp:GridView ID="gv" runat="server" GridLines="None" onrowdatabound="data_enlace"></asp:GridView>
          </asp:Panel>
          </td>
          <td valing="top">
              <div id='recargar'><img class='close' width="50" height="50" src='../img/refresh.png' alt='' /></div>
          </td>
          </tr>
          </table>
          </center>
          </asp:Panel>
         <asp:Panel ID="snuevo" runat="server">
         <center>
         <asp:Label ID="laberror" runat="server"></asp:Label><br />
             <!--
                 /*create table struc_tabla(
               id int identity,
               agencia varchar(50),
               indice int,
               nombretabla varchar(50),
               nombrescolumnas varchar(2000),
               tiposcolumnas varchar(2000)
             )*/
             -->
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
         <td align="right">Nombre Tabla</td>
         <td><asp:TextBox ID="t2" runat="server" Width="300px" MaxLength="50"></asp:TextBox></td>
         </tr>   
         </table><br /><br />
         <input id="boton2" type="button" onclick="act_boton();" />
         </center>
         </asp:Panel>
         </div>         
       <ul id="myMenu" class="contextMenu">
			<li class="New"><a href="#New"><img id="pop1" src="../img/3a.png" border="0" alt="" /></a></li>
            <li class="Editar"><a href="#Editar"><img id="pop2" src="../img/7a.png" border="0" alt="" /></a></li>
            <li class="Delete"><a href="#Delete"><img id="pop3" src="../img/4a.png" border="0" alt="" /></a></li>
		</ul>
    </form>
</body>
</html>