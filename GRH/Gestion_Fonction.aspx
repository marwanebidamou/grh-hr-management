<%@ Page Title="" Language="C#" MasterPageFile="~/GRH.Master" AutoEventWireup="true" CodeBehind="Gestion_Fonction.aspx.cs" Inherits="GRH.Gestion_Fonction" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Gestion Fonction</title>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <form runat="server" id="frm">
        <div class="center_div">
          <div class="form-group">
          <label for="txtNumF">Numéro Fonction</label>
          <input type="text" class="form-control" id="txtNumF" placeholder="Entrer Numéro de fonction Ex:F0123" maxlength="10" required="required"  runat="server"/>
          </div>
          <div class="form-group">
          <label for="txtNomF">Nom Fonction</label>
          <input type="text" class="form-control" id="txtNomF" placeholder="Entrer le nom de fonction" maxlength="100" required="required"  runat="server"/>
          </div>
          <div class="form-group">
            <asp:Button CssClass="btn btn-primary center-block btn-block " ID="btnAddFonction" Text="Ajouter" runat="server" OnClick="btnAddFonction_Click"   />
          </div>
          </div>
        <br />
          <asp:GridView ID="GridViewFonction" runat="server" AutoGenerateColumns="False"  AllowPaging="True" AllowSorting="True"
        Align="Center" CssClass="table table-bordered"  CellPadding="4" ForeColor="#333333" GridLines="None" DataKeyNames="NumF" DataSourceID="SqlDataSourceFonction">
                      <Columns>
                          <asp:CommandField ShowDeleteButton="True" ShowEditButton="True" />
                          <asp:BoundField DataField="NumF" HeaderText="Numéro Fonction" ReadOnly="True" SortExpression="NumF" />
                          <asp:BoundField DataField="NomF" HeaderText="Nom Fonction" SortExpression="NomF" />
                      </Columns>
                      <EditRowStyle BackColor="#99ccff" />
            <EmptyDataTemplate>
                La liste des fonctions est vide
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
              </asp:GridView>
        <asp:SqlDataSource ID="SqlDataSourceFonction" runat="server" ConnectionString="<%$ ConnectionStrings:GRHConnectionString %>" DeleteCommand="DELETE FROM [Fonction] WHERE [NumF] = @NumF" InsertCommand="INSERT INTO [Fonction] ([NumF], [NomF]) VALUES (@NumF, @NomF)" SelectCommand="SELECT [NumF], [NomF] FROM [Fonction] ORDER BY [NumF], [NomF]" UpdateCommand="UPDATE [Fonction] SET [NomF] = @NomF WHERE [NumF] = @NumF">
            <DeleteParameters>
                <asp:Parameter Name="NumF" Type="String" />
            </DeleteParameters>
            <InsertParameters>
                <asp:Parameter Name="NumF" Type="String" />
                <asp:Parameter Name="NomF" Type="String" />
            </InsertParameters>
            <UpdateParameters>
                <asp:Parameter Name="NomF" Type="String" />
                <asp:Parameter Name="NumF" Type="String" />
            </UpdateParameters>
        </asp:SqlDataSource>
        </form>
</asp:Content>
