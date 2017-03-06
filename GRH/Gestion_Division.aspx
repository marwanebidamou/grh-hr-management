<%@ Page Title="" Language="C#" MasterPageFile="~/GRH.Master" AutoEventWireup="true" CodeBehind="Gestion_Division.aspx.cs" Inherits="GRH.Gestion_Division" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Gestion Division</title>
    <link rel="stylesheet" href="http://fonts.googleapis.com/css?family=Roboto:400,100,300,500"/>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!--***********************  Form  *********************-->
    <form runat="server" id="frm">
        <div class="center_div">
          <div class="form-group">
          <label for="txtnumDiv">Numéro Division</label>
          <input type="text" class="form-control" id="txtnumDiv" aria-describedby="NumDiv" placeholder="Entrer Numéro de division Ex:S0123" maxlength="10" required="required"  runat="server"/>
          </div>
          <div class="form-group">
          <label for="txtnomDiv">Nom Division</label>
          <input type="text" class="form-control" id="txtnomDiv" placeholder="Entrer le nom de division" maxlength="100" required="required"  runat="server"/>
          </div>
          <div class="form-group">
            <asp:Button CssClass="btn btn-primary center-block btn-block " ID="btnAddDivision" Text="Ajouter" runat="server" OnClick="btnAddDivision_Click"   />
          </div>
          </div>
        <br />
        <asp:GridView ID="GridViewDivision" runat="server" AutoGenerateColumns="False" DataKeyNames="NumDiv" DataSourceID="SqlDataSourceDivision" AllowPaging="True" AllowSorting="True"
        Align="Center" CssClass="table table-bordered"  CellPadding="4" ForeColor="#333333" GridLines="None">
        <Columns>
            <asp:CommandField ShowDeleteButton="True" ShowEditButton="True" />
            <asp:BoundField DataField="NumDiv" HeaderText="Numéro Division" ReadOnly="True" SortExpression="NumDiv" />
            <asp:BoundField DataField="NomDiv" HeaderText="Nom Division" SortExpression="NomDiv" />
        </Columns>
        <EditRowStyle BackColor="#99ccff" />
            <EmptyDataTemplate>
                La liste des division est vide
            </EmptyDataTemplate>
            <FooterStyle BackColor="#31B0D5" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="#31B0D5" Font-Bold="True" ForeColor="White" />
            <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
            <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
            <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
            <SortedAscendingCellStyle BackColor="#E9E7E2" />
            <SortedAscendingHeaderStyle BackColor="#506C8C" />
            <SortedDescendingCellStyle BackColor="#FFFDF8" />
            <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
        <EmptyDataTemplate>
            La liste des division est vide
        </EmptyDataTemplate>
    </asp:GridView>
    
    
        <asp:SqlDataSource ID="SqlDataSourceDivision" runat="server" ConnectionString="<%$ ConnectionStrings:GRHConnectionString %>" DeleteCommand="DELETE FROM [Division] WHERE [NumDiv] = @NumDiv" InsertCommand="INSERT INTO [Division] ([NumDiv], [NomDiv]) VALUES (@NumDiv, @NomDiv)" SelectCommand="SELECT [NumDiv], [NomDiv] FROM [Division] ORDER BY [NumDiv], [NomDiv]" UpdateCommand="UPDATE [Division] SET [NomDiv] = @NomDiv WHERE [NumDiv] = @NumDiv">
            <DeleteParameters>
                <asp:Parameter Name="NumDiv" Type="String" />
            </DeleteParameters>
            <InsertParameters>
                <asp:Parameter Name="NumDiv" Type="String" />
                <asp:Parameter Name="NomDiv" Type="String" />
            </InsertParameters>
            <UpdateParameters>
                <asp:Parameter Name="NomDiv" Type="String" />
                <asp:Parameter Name="NumDiv" Type="String" />
            </UpdateParameters>
        </asp:SqlDataSource>
    </form>

</asp:Content>
