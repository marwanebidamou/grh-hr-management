<%@ Page Title="" Language="C#" MasterPageFile="~/GRH.Master" AutoEventWireup="true" CodeBehind="Gestion_Service.aspx.cs" Inherits="GRH.Gestion_Service" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
        <title>Gestion Service</title>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <form runat="server" id="frmService">
        <div class="center_div">
          <div class="form-group">
          <label for="txtnumS">Numéro Service</label>
          <input type="text" class="form-control" id="txtnumS" aria-describedby="NumDiv" placeholder="Entrer Numéro de service Ex:S0123" maxlength="10" required="required"  runat="server"/>
          </div>
          <div class="form-group">
          <label for="txtnomS">Nom Service</label>
          <input type="text" class="form-control" id="txtnomS" placeholder="Entrer le nom de service" maxlength="100" required="required"  runat="server"/>
          </div>
          <div class="form-group">
          <label for="txtnomS">Division</label>
          <asp:DropDownList  CssClass="form-control" id="ddDiv"   required="required"  runat="server" DataSourceID="SqlDataSourceDivDD" DataTextField="NumNom" DataValueField="Num">

          </asp:DropDownList>
              <asp:SqlDataSource ID="SqlDataSourceDivDD" runat="server" ConnectionString="<%$ ConnectionStrings:GRHConnectionString %>" SelectCommand="SELECT [Num], [NumNom] FROM [V_DivisionDD] ORDER BY [Num], [NumNom]"></asp:SqlDataSource>
          </div>
          <div class="form-group">
            <asp:Button CssClass="btn btn-primary center-block btn-block " ID="btnAddService" Text="Ajouter" runat="server" OnClick="btnAddService_Click"   />
          </div>
          </div>
        <asp:GridView ID="GridView1" runat="server" AllowPaging="True" AutoGenerateColumns="False" DataKeyNames="NumService" DataSourceID="SqlDataSourceService"
            Align="Center" CssClass="table table-bordered"  CellPadding="4" ForeColor="#333333" GridLines="None" AllowSorting="True">
            <Columns>
                <asp:CommandField ShowDeleteButton="True" ShowEditButton="True" />
                <asp:BoundField DataField="NumService" HeaderText="Numéro Service" ReadOnly="True" SortExpression="NumService" />
                <asp:BoundField DataField="NomService" HeaderText="Nom Service" SortExpression="NomService" />
                <asp:TemplateField HeaderText="Division" SortExpression="NumDiv">
                    <EditItemTemplate>
                        <asp:DropDownList ID="DropDownList1" runat="server" 
                            DataSourceID="SqlDataSourceDivDD" DataTextField="NumNom" DataValueField="Num" 
                            SelectedValue='<%# Bind("NumDiv") %>'>
                        </asp:DropDownList>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label1" runat="server" Text='<%# Bind("NumDiv") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <EditRowStyle BackColor="#99ccff" />
            <EmptyDataTemplate>
                La liste des services est vide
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
        <asp:SqlDataSource ID="SqlDataSourceService" runat="server" ConnectionString="<%$ ConnectionStrings:GRHConnectionString %>" DeleteCommand="DELETE FROM [ServiceE] WHERE [NumService] = @NumService" InsertCommand="INSERT INTO [ServiceE] ([NumService], [NomService], [NumDiv]) VALUES (@NumService, @NomService, @NumDiv)" SelectCommand="SELECT [NumService], [NomService], [NumDiv] FROM [ServiceE] ORDER BY [NumService], [NomService], [NumDiv]" UpdateCommand="UPDATE [ServiceE] SET [NomService] = @NomService, [NumDiv] = @NumDiv WHERE [NumService] = @NumService">
            <DeleteParameters>
                <asp:Parameter Name="NumService" Type="String" />
            </DeleteParameters>
            <InsertParameters>
                <asp:Parameter Name="NumService" Type="String" />
                <asp:Parameter Name="NomService" Type="String" />
                <asp:Parameter Name="NumDiv" Type="String" />
            </InsertParameters>
            <UpdateParameters>
                <asp:Parameter Name="NomService" Type="String" />
                <asp:Parameter Name="NumDiv" Type="String" />
                <asp:Parameter Name="NumService" Type="String" />
            </UpdateParameters>
        </asp:SqlDataSource>
        <br />
        </form>
</asp:Content>
