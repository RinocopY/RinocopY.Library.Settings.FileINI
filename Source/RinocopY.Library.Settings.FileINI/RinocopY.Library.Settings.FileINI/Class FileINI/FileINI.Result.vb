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

' ================================================================================
' Result-Code-Vorlage
' ================================================================================
'
' [None] = 0
' Kein Ergebnis / nicht gesetzt.
'
' --------------------------------------------------------------------------------
' 1-99
' Normale Ergebnisse oder erwartete Zustände.
' --------------------------------------------------------------------------------
'
' [Success] = 1
' Die Vorgang wurde erfolgreich ausgeführt.
'
' [Exists] = 10
' Das angefragte Objekt ist vorhanden.
'
' [NotExists] = 11
' Das angefragte Objekt ist nicht vorhanden.
'
' [AlreadyExists] = 12
' Das Objekt existiert bereits.
'
' [NotFound] = 13
' Das Objekt wurde nicht gefunden.
'
' [Empty] = 14
' Das Objekt oder Ergebnis ist leer.
'
' [NotEmpty] = 15
' Das Objekt ist nicht leer.
'
' --------------------------------------------------------------------------------
' 100-199
' Ungültige Eingaben, Argumente oder Parameter.
' --------------------------------------------------------------------------------
'
' [InvalidArgument] = 100
' Ein übergebenes Argument ist ungültig.
'
' [ArgumentNull] = 101
' Ein erforderliches Argument ist Nothing.
'
' [ArgumentEmpty] = 102
' Ein erforderliches Argument ist leer.
'
' [ArgumentOutOfRange] = 103
' Ein Argument liegt außerhalb des gültigen Bereichs.
'
' [InvalidPath] = 110
' Ein Pfad ist ungültig.
'
' [InvalidFilePath] = 111
' Ein Dateipfad ist ungültig.
'
' [InvalidKeyPath] = 112
' Ein Schlüsselpfad ist ungültig.
'
' [InvalidSubKeyPath] = 113
' Ein Unterschlüsselpfad ist ungültig.
'
' [InvalidName] = 120
' Ein Name ist ungültig.
'
' [InvalidKeyName] = 121
' Ein Schlüsselname ist ungültig.
'
' [InvalidValueName] = 122
' Ein Wertname ist ungültig.
'
' [InvalidSectionName] = 123
' Ein Abschnittsname ist ungültig.
'
' [InvalidAttributeName] = 124
' Ein Attributname ist ungültig.
'
' [InvalidNodeName] = 125
' Ein Knotenname ist ungültig.
'
' [InvalidArgumentName] = 126
' Ein Argumentname ist ungültig.
'
' [InvalidValue] = 130
' Ein Wert ist ungültig.
'
' [InvalidValueData] = 131
' Wertdaten sind ungültig.
'
' [InvalidValueKind] = 132
' Der Werttyp ist ungültig.
'
' [InvalidIndex] = 133
' Ein Index ist ungültig.
'
' [InvalidMode] = 134
' Ein Modus ist ungültig.
'
' [InvalidEncoding] = 135
' Eine Zeichenkodierung ist ungültig.
'
' [InvalidHive] = 140
' Der Registry-Hive ist ungültig.
'
' [InvalidView] = 141
' Die Registry-View ist ungültig.
'
' [MissingArgument] = 150
' Ein erforderliches Argument fehlt.
'
' [DuplicateArgument] = 151
' Ein Argument wurde mehrfach angegeben.
'
' [UnknownArgument] = 152
' Ein unbekanntes Argument wurde angegeben.
'
' [MissingValue] = 153
' Ein erforderlicher Wert fehlt.
'
' [UnexpectedValue] = 154
' Ein unerwarteter Wert wurde angegeben.
'
' --------------------------------------------------------------------------------
' 200-299
' Nicht gefunden oder Zielobjekt fehlt.
' --------------------------------------------------------------------------------
'
' [KeyNotFound] = 200
' Der Schlüssel wurde nicht gefunden.
'
' [ValueNotFound] = 201
' Der Wert wurde nicht gefunden.
'
' [FileNotFound] = 202
' Die Datei wurde nicht gefunden.
'
' [DirectoryNotFound] = 203
' Das Verzeichnis wurde nicht gefunden.
'
' [SectionNotFound] = 204
' Der Abschnitt wurde nicht gefunden.
'
' [NodeNotFound] = 205
' Der Knoten wurde nicht gefunden.
'
' [AttributeNotFound] = 206
' Das Attribut wurde nicht gefunden.
'
' [ArgumentNotFound] = 207
' Das Argument wurde nicht gefunden.
'
' [ParentNotFound] = 208
' Das übergeordnete Objekt wurde nicht gefunden.
'
' [RootNotFound] = 209
' Das Stammobjekt wurde nicht gefunden.
'
' --------------------------------------------------------------------------------
' 300-399
' Zugriff, Rechte oder Sicherheit.
' --------------------------------------------------------------------------------
'
' [AccessDenied] = 300
' Der Zugriff wurde verweigert.
'
' [SecurityDenied] = 301
' Der Zugriff wurde aus Sicherheitsgründen verweigert.
'
' [PermissionDenied] = 302
' Die erforderliche Berechtigung fehlt.
'
' [ReadOnly] = 303
' Das Ziel ist schreibgeschützt.
'
' --------------------------------------------------------------------------------
' 400-499
' Format, Syntax oder Parsing.
' --------------------------------------------------------------------------------
'
' [InvalidFormat] = 400
' Das Format ist ungültig.
'
' [InvalidSyntax] = 401
' Die Syntax ist ungültig.
'
' [ParseError] = 402
' Beim Parsen ist ein Fehler aufgetreten.
'
' [InvalidXml] = 403
' Der XML-Inhalt ist ungültig.
'
' [InvalidIni] = 404
' Der INI-Inhalt ist ungültig.
'
' [InvalidCommandLine] = 405
' Die Command-Line ist ungültig.
'
' --------------------------------------------------------------------------------
' 500-599
' Datei, Ein-/Ausgabe, Lesen oder Schreiben.
' --------------------------------------------------------------------------------
'
' [ReadError] = 500
' Beim Lesen ist ein Fehler aufgetreten.
'
' [WriteError] = 501
' Beim Schreiben ist ein Fehler aufgetreten.
'
' [FileLocked] = 502
' Die Datei ist gesperrt.
'
' [FileAlreadyExists] = 503
' Die Datei existiert bereits.
'
' [LoadError] = 504
' Beim Laden ist ein Fehler aufgetreten.
'
' [SaveError] = 505
' Beim Speichern ist ein Fehler aufgetreten.
'
' --------------------------------------------------------------------------------
' 600-699
' Daten, Datentyp, Konvertierung oder Validierung.
' --------------------------------------------------------------------------------
'
' [InvalidData] = 600
' Die Daten sind ungültig.
'
' [InvalidDataType] = 601
' Der Datentyp ist ungültig.
'
' [ConversionError] = 602
' Bei der Konvertierung ist ein Fehler aufgetreten.
'
' [ValidationError] = 603
' Bei der Validierung ist ein Fehler aufgetreten.
'
' [UnsupportedValueKind] = 604
' Der Werttyp wird nicht unterstützt.
'
' --------------------------------------------------------------------------------
' 700-799
' Vorgang oder aktueller Zustand nicht erlaubt.
' --------------------------------------------------------------------------------
'
' [nicht erlaubte Vorgang] = 700
' Die Vorgang ist nicht erlaubt.
'
' [VorgangFailed] = 701
' Die Vorgang ist fehlgeschlagen.
'
' [NotSupported] = 702
' Die Vorgang wird nicht unterstützt.
'
' [NotImplemented] = 703
' Die Funktion ist nicht implementiert.
'
' --------------------------------------------------------------------------------
' 800-899
' Verschlüsselung oder Entschlüsselung.
' --------------------------------------------------------------------------------
'
' [InvalidCryptKey] = 800
' Der Verschlüsselungsschlüssel ist ungültig.
'
' [CryptKeyRequired] = 801
' Ein Verschlüsselungsschlüssel ist erforderlich.
'
' [EncryptError] = 802
' Beim Verschlüsseln ist ein Fehler aufgetreten.
'
' [DecryptError] = 803
' Beim Entschlüsseln ist ein Fehler aufgetreten.
'
' [InvalidCryptFormat] = 804
' Das Verschlüsselungsformat ist ungültig.
'
' [CryptDataCorrupt] = 805
' Die verschlüsselten Daten sind beschädigt.
'
' [CryptIntegrityFailed] = 806
' Die Integritätsprüfung der verschlüsselten Daten ist fehlgeschlagen.
'
' [CryptNotSupported] = 807
' Die Verschlüsselung wird nicht unterstützt.
'
' --------------------------------------------------------------------------------
' 900-999
' Allgemeine Fehler.
' --------------------------------------------------------------------------------
'
' [Error] = 900
' Ein allgemeiner Fehler ist aufgetreten.
'
' [UnexpectedError] = 901
' Ein unerwarteter Fehler ist aufgetreten.
'
' [Exception] = 902
' Eine Ausnahme ist aufgetreten.
'
' ================================================================================

' Öffnet die technische Partial-Hülle FileINI, damit die zugehörigen Library-Bereiche auf mehrere Dateien verteilt bleiben können.
Partial Public Class FileINI

    ''' <summary>
    ''' Bündelt Ergebniswerte, damit der Aufrufer Erfolg, ungültige Eingaben, fehlende Einträge und Fehler eindeutig unterscheiden kann.
    ''' </summary>
    Partial Public Class Result

        ''' <summary>
        ''' Beschreibt die Ergebniswerte für das Erstellen.
        ''' </summary>
        Public Enum [Create]

            ' Kennzeichnet einen noch nicht gesetzten Ergebniszustand, damit ein unverarbeiteter Rückgabewert eindeutig erkennbar bleibt.
            [None] = 0

            ' Kennzeichnet einen erfolgreich abgeschlossenen Vorgang, damit der Aufrufer den positiven Abschluss eindeutig auswerten kann.
            [Success] = 1

            ' Kennzeichnet ein bereits vorhandenes Zielobjekt, damit der Aufrufer eine doppelte Anlage getrennt von Fehlern behandeln kann.
            [AlreadyExists] = 12

            ' Kennzeichnet einen ungültigen Dateipfad, damit der Aufrufer Dateizugriffe nicht mit einer fehlerhaften Zielangabe fortsetzt.
            [InvalidFilePath] = 111

            ' Kennzeichnet ein nicht gefundenes Verzeichnis, damit der Aufrufer fehlende Zielordner gezielt behandeln kann.
            [DirectoryNotFound] = 203

            ' Kennzeichnet verweigerten Zugriff, damit der Aufrufer Rechteprobleme getrennt von Daten- oder Formatfehlern behandeln kann.
            [AccessDenied] = 300

            ' Kennzeichnet einen Schreibfehler, damit der Aufrufer fehlgeschlagene Ausgabeoperationen getrennt behandeln kann.
            [WriteError] = 501

            ' Kennzeichnet einen unerwarteten Fehler beim Erstellen, damit der Aufrufer diesen Fehlerpfad getrennt behandeln kann.
            [Error] = 900

        End Enum

        ''' <summary>
        ''' Beschreibt die Ergebniswerte für das Löschen.
        ''' </summary>
        Public Enum [Delete]

            ' Kennzeichnet einen noch nicht gesetzten Ergebniszustand, damit ein unverarbeiteter Rückgabewert eindeutig erkennbar bleibt.
            [None] = 0

            ' Kennzeichnet einen erfolgreich abgeschlossenen Vorgang, damit der Aufrufer den positiven Abschluss eindeutig auswerten kann.
            [Success] = 1

            ' Kennzeichnet eine nicht gefundene Datei, damit der Aufrufer fehlende Speicherdateien getrennt behandeln kann.
            [FileNotFound] = 202

            ' Kennzeichnet einen ungültigen Dateipfad, damit der Aufrufer Dateizugriffe nicht mit einer fehlerhaften Zielangabe fortsetzt.
            [InvalidFilePath] = 111

            ' Kennzeichnet verweigerten Zugriff, damit der Aufrufer Rechteprobleme getrennt von Daten- oder Formatfehlern behandeln kann.
            [AccessDenied] = 300

            ' Kennzeichnet ein schreibgeschütztes Ziel, damit der Aufrufer Schreibvorgänge nicht gegen ein unveränderbares Objekt fortsetzt.
            [ReadOnly] = 303

            ' Kennzeichnet einen Schreibfehler, damit der Aufrufer fehlgeschlagene Ausgabeoperationen getrennt behandeln kann.
            [WriteError] = 501

            ' Kennzeichnet einen unerwarteten Fehler beim Löschen, damit der Aufrufer diesen Fehlerpfad getrennt behandeln kann.
            [Error] = 900

        End Enum

        ''' <summary>
        ''' Beschreibt die Ergebniswerte für die Existenzprüfung.
        ''' </summary>
        Public Enum [Exists]

            ' Kennzeichnet einen noch nicht gesetzten Ergebniszustand, damit ein unverarbeiteter Rückgabewert eindeutig erkennbar bleibt.
            [None] = 0

            ' Kennzeichnet ein vorhandenes Zielobjekt, damit der Aufrufer den gefundenen Zustand getrennt behandeln kann.
            [Exists] = 10

            ' Kennzeichnet ein nicht vorhandenes Zielobjekt, damit der Aufrufer einen fehlenden Eintrag ohne Ausnahme auswerten kann.
            [NotExists] = 11

            ' Kennzeichnet einen ungültigen Dateipfad, damit der Aufrufer Dateizugriffe nicht mit einer fehlerhaften Zielangabe fortsetzt.
            [InvalidFilePath] = 111

            ' Kennzeichnet verweigerten Zugriff, damit der Aufrufer Rechteprobleme getrennt von Daten- oder Formatfehlern behandeln kann.
            [AccessDenied] = 300

            ' Kennzeichnet einen Lesefehler, damit der Aufrufer fehlgeschlagene Eingabeoperationen getrennt behandeln kann.
            [ReadError] = 500

            ' Kennzeichnet einen unerwarteten Fehler bei der Existenzprüfung, damit der Aufrufer diesen Fehlerpfad getrennt behandeln kann.
            [Error] = 900

        End Enum

        ''' <summary>
        ''' Beschreibt die Ergebniswerte für das Leeren der INI-Datei.
        ''' </summary>
        Public Enum [Clear]

            ' Kennzeichnet einen noch nicht gesetzten Ergebniszustand, damit ein unverarbeiteter Rückgabewert eindeutig erkennbar bleibt.
            [None] = 0

            ' Kennzeichnet einen erfolgreich abgeschlossenen Vorgang, damit der Aufrufer den positiven Abschluss eindeutig auswerten kann.
            [Success] = 1

            ' Kennzeichnet eine nicht gefundene Datei, damit der Aufrufer fehlende Speicherdateien getrennt behandeln kann.
            [FileNotFound] = 202

            ' Kennzeichnet einen ungültigen Dateipfad, damit der Aufrufer Dateizugriffe nicht mit einer fehlerhaften Zielangabe fortsetzt.
            [InvalidFilePath] = 111

            ' Kennzeichnet verweigerten Zugriff, damit der Aufrufer Rechteprobleme getrennt von Daten- oder Formatfehlern behandeln kann.
            [AccessDenied] = 300

            ' Kennzeichnet ein schreibgeschütztes Ziel, damit der Aufrufer Schreibvorgänge nicht gegen ein unveränderbares Objekt fortsetzt.
            [ReadOnly] = 303

            ' Kennzeichnet einen Schreibfehler, damit der Aufrufer fehlgeschlagene Ausgabeoperationen getrennt behandeln kann.
            [WriteError] = 501

            ' Kennzeichnet einen unerwarteten Fehler bei Leeren der Struktur, damit der Aufrufer unerwartete Ausnahmen getrennt behandeln kann.
            [Error] = 900

        End Enum

        ''' <summary>
        ''' Beschreibt die Ergebniswerte für das Speichern der INI-Settings.
        ''' </summary>
        Public Enum [Save]

            ' Kennzeichnet einen noch nicht gesetzten Ergebniszustand, damit ein unverarbeiteter Rückgabewert eindeutig erkennbar bleibt.
            [None] = 0

            ' Kennzeichnet einen erfolgreich abgeschlossenen Vorgang, damit der Aufrufer den positiven Abschluss eindeutig auswerten kann.
            [Success] = 1

            ' Kennzeichnet einen ungültigen Dateipfad, damit der Aufrufer Dateizugriffe nicht mit einer fehlerhaften Zielangabe fortsetzt.
            [InvalidFilePath] = 111

            ' Kennzeichnet einen ungültigen Wert, damit der Aufrufer fehlerhafte Nutzdaten gezielt behandeln kann.
            [InvalidValue] = 130

            ' Kennzeichnet ein nicht gefundenes Verzeichnis, damit der Aufrufer fehlende Zielordner gezielt behandeln kann.
            [DirectoryNotFound] = 203

            ' Kennzeichnet verweigerten Zugriff, damit der Aufrufer Rechteprobleme getrennt von Daten- oder Formatfehlern behandeln kann.
            [AccessDenied] = 300

            ' Kennzeichnet ein schreibgeschütztes Ziel, damit der Aufrufer Schreibvorgänge nicht gegen ein unveränderbares Objekt fortsetzt.
            [ReadOnly] = 303

            ' Kennzeichnet einen Schreibfehler, damit der Aufrufer fehlgeschlagene Ausgabeoperationen getrennt behandeln kann.
            [WriteError] = 501

            ' Kennzeichnet einen unerwarteten Fehler bei Speichern der Settings, damit der Aufrufer unerwartete Ausnahmen getrennt behandeln kann.
            [Error] = 900

        End Enum

        ''' <summary>
        ''' Beschreibt die möglichen Ergebnisse des Vorgangs Encrypt.
        ''' </summary>
        Public Enum [Encrypt]

            ' Kennzeichnet einen noch nicht gesetzten Ergebniszustand, damit ein unverarbeiteter Rückgabewert eindeutig erkennbar bleibt.
            [None] = 0

            ' Kennzeichnet einen erfolgreich abgeschlossenen Vorgang, damit der Aufrufer den positiven Abschluss eindeutig auswerten kann.
            [Success] = 1

            ' Kennzeichnet einen ungültigen Dateipfad, damit der Aufrufer Dateizugriffe nicht mit einer fehlerhaften Zielangabe fortsetzt.
            [InvalidFilePath] = 111

            ' Kennzeichnet einen ungültigen Namen für den verschlüsselten Settings-Block.
            [InvalidEncryptedValueName] = 132

            ' Kennzeichnet einen ungültigen Schlüssel für die Settings-Verschlüsselung.
            [InvalidEncryptionKey] = 133

            ' Kennzeichnet einen Fehler beim Laden der INI-Settings vor dem Aufbau des verschlüsselten RSEV1-Blocks.
            [LoadError] = 510

            ' Kennzeichnet einen Fehler beim Speichern der INI-Settings nach der Verschlüsselungs- oder Entschlüsselungsverarbeitung.
            [SaveError] = 511

            ' Kennzeichnet einen unerwarteten Fehler beim Verschlüsseln der RSEV1-Nutzdaten.
            [Error] = 900

        End Enum

        ''' <summary>
        ''' Beschreibt die möglichen Ergebnisse des Vorgangs Decrypt.
        ''' </summary>
        Public Enum [Decrypt]

            ' Kennzeichnet einen noch nicht gesetzten Ergebniszustand, damit ein unverarbeiteter Rückgabewert eindeutig erkennbar bleibt.
            [None] = 0

            ' Kennzeichnet einen erfolgreich abgeschlossenen Vorgang, damit der Aufrufer den positiven Abschluss eindeutig auswerten kann.
            [Success] = 1

            ' Kennzeichnet einen ungültigen Dateipfad, damit der Aufrufer Dateizugriffe nicht mit einer fehlerhaften Zielangabe fortsetzt.
            [InvalidFilePath] = 111

            ' Kennzeichnet einen ungültigen Namen für den verschlüsselten Settings-Block.
            [InvalidEncryptedValueName] = 132

            ' Kennzeichnet einen ungültigen Schlüssel für die Settings-Verschlüsselung.
            [InvalidEncryptionKey] = 133

            ' Kennzeichnet einen Fehler beim Laden des verschlüsselten INI-Settings-Blocks.
            [LoadEncryptedError] = 512

            ' Kennzeichnet einen Fehler beim Speichern der INI-Settings nach der Verschlüsselungs- oder Entschlüsselungsverarbeitung.
            [SaveError] = 511

            ' Kennzeichnet einen unerwarteten Fehler beim Entschlüsseln der RSEV1-Nutzdaten.
            [Error] = 900

        End Enum

    End Class

End Class