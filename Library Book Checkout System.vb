
Imports MySql.Data.MySqlClient

Public Class Library_Book_Checkout_System
    Dim connStr As String = "server=localhost;user=root;password=Abie164;database=library_book_checkout_system;"
    Dim conn As New MySqlConnection(connStr)

    Private Sub Library_Book_Checkout_System_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            conn.Open()
            MessageBox.Show("✅ Connection Successful!", "MySQL Connection", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("❌ Connection Failed: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            conn.Close()
        End Try
    End Sub
    Private Sub checkoutbtn_Click(sender As Object, e As EventArgs) Handles checkoutbtn.Click
        Try
            Dim checkoutDate As Date = Me.checkoutdate.Value
            Dim dueDate As Date = checkoutDate.AddDays(14)

            duedateTxt.Text = dueDate.ToShortDateString()
            conn.Open()

            Dim query As String = "INSERT INTO loans (Book_ID, Borrower_Name, Checkout_Date, Due_Date) VALUES (@Book_ID, @Borrower_Name, @Checkout_Date, @Due_Date)"
            Dim cmd As New MySqlCommand(query, conn)

            cmd.Parameters.AddWithValue("@Book_ID", bookidtxt.Text)
            cmd.Parameters.AddWithValue("@Borrower_Name", nametxt.Text)
            cmd.Parameters.AddWithValue("@Checkout_Date", checkoutDate)
            cmd.Parameters.AddWithValue("@Due_Date", dueDate)
            cmd.ExecuteNonQuery()
            MessageBox.Show("📘 Book checked out successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("⚠️ Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub btnViewLoans_Click(sender As Object, e As EventArgs) Handles viewloandbtn.Click
        Dim connStr As String = "server=localhost;user=root;password=Abie164;database=library_book_checkout_system;"
        Dim conn As New MySqlConnection(connStr)

        Try
            conn.Open()
            Dim query As String = "SELECT * FROM loans"
            Dim cmd As New MySqlCommand(query, conn)
            Dim adapter As New MySqlDataAdapter(cmd)
            Dim table As New DataTable()
            adapter.Fill(table)

            datagrid.DataSource = table ' Show the data in the DataGridView

            MessageBox.Show("All loans loaded successfully!")
        Catch ex As MySqlException
            MessageBox.Show("Error: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub duedateTxt_TextChanged(sender As Object, e As EventArgs) Handles duedateTxt.TextChanged

    End Sub
End Class