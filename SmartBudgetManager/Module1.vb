Imports System
Imports System.Windows.Forms

Module Module1
    <STAThread()>
    Sub Main()
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)


        EnsureDatabase()


        Application.Run(New MainForm())
    End Sub
End Module

