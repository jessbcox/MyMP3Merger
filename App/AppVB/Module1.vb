Module Module1

    Sub Main()
        Dim stacktrace As String
        Try
            Throw New Exception
        Catch e As Exception
            stacktrace = e.StackTrace
        End Try
    End Sub

End Module
