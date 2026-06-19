' ================================================================================
' RinocopY.Library.Settings.FileINI
' Copyright (c) 2026 Severino Remus / RinocopY
' Alle Rechte vorbehalten. / All rights reserved.
'
' Diese Datei ist Bestandteil von RinocopY.Library.Settings.FileINI.
' Weitere Informationen befinden sich in der Datei LICENSE.md.
'
' This file is part of RinocopY.Library.Settings.FileINI.
' For more information, see the LICENSE.md file.
' ================================================================================

' Öffnet die technische Partial-Hülle FileINI, damit die zugehörigen Library-Bereiche auf mehrere Dateien verteilt bleiben können.
Partial Public Class FileINI

    ''' <summary>
    ''' Beschreibt die unterstützten Wertarten für gespeicherte Settings-Werte.
    ''' </summary>
    Public Enum ValueKind

        ' Kennzeichnet einen einfachen Textwert.
        [String] = 1

        ' Kennzeichnet einen Textwert mit möglichen Umgebungsvariablen.
        [ExpandString] = 2

        ' Kennzeichnet Binärdaten.
        [Binary] = 3

        ' Kennzeichnet einen 32-Bit-Ganzzahlwert.
        [DWord] = 4

        ' Kennzeichnet mehrere Textwerte in einem gespeicherten Wert.
        [MultiString] = 7

        ' Kennzeichnet einen 64-Bit-Ganzzahlwert.
        [QWord] = 11

    End Enum

End Class