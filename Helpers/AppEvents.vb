Namespace Helpers
    Public Module AppEvents
        Public Event DataChanged()

        Public Sub RaiseDataChanged()
            RaiseEvent DataChanged()
        End Sub
    End Module
End Namespace
