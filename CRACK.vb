Imports System.IO

Public Class CRACK
    ':::Ruta donde crearemos nuestro archivo txt
    Dim ruta As String = "C:\Program Files" & "\Mozilla Firefox\"
    ':::Nombre del archivo
    Dim archivo As String = "mozilla.cfg"
    ':::Ruta donde crearemos nuestro archivo txt
    Dim ruta2 As String = "C:\Program Files\Mozilla Firefox\defaults\pref\"
    ':::Nombre del archivo
    Dim archivo2 As String = "autoconfig.js"
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        mozillaCFG()
        roaming()
        MsgBox("Archivo creado correctamente", MsgBoxStyle.Information, ":::ING FRANKLIN RODRIGUEZ CSS VERAGUAS:::")
    End Sub

    Private Sub mozillaCFG()
        Dim fs As FileStream

        ':::Validamos si la carpeta de ruta existe, si no existe la creamos
        Try
            If File.Exists(ruta) Then

                ':::Si la carpeta existe creamos o sobreescribios el archivo txt
                fs = File.Create(ruta & archivo)
                fs.Close()
                'MsgBox("Archivo creado correctamente", MsgBoxStyle.Information, ":::Aprendamos de Programación:::")
            Else

                ':::Si la carpeta no existe la creamos
                Directory.CreateDirectory(ruta)

                ':::Una vez creada la carpeta creamos o sobreescribios el archivo txt
                fs = File.Create(ruta & archivo)
                fs.Close()
                'MsgBox("Archivo creado correctamente", MsgBoxStyle.Information, ":::Aprendamos de Programación:::")
            End If

        Catch ex As Exception
            MsgBox("Se presento un problema al momento de crear el archivo: " & ex.Message, MsgBoxStyle.Critical, ":::Aprendamos de Programación:::")
        End Try

        ':::Creamos un objeto de tipo StreamWriter que nos permite escribir en ficheros TXT
        ':::El unico cambio es que agregamos el valor TRUE con el fin de indicar que queremos
        ':::Seguir agregando los registros y no sobreescribirlos
        Dim escribir As New StreamWriter(ruta & archivo, True)
        Try
            ':::Escribimos una linea en nuestro archivo TXT con el formato que este separado por coma (,)
            escribir.WriteLine("// Firefox must be configured to allow only TLS.")
            escribir.WriteLine(" lockPref(""security.tls.version.min"", 1);")
            escribir.Close()
            'MsgBox("Registro guardado correctamente", MsgBoxStyle.Information, ":::Aprendamos de Programación:::")
        Catch ex As Exception
            MsgBox("Se presento un problema al escribir en el archivo: " & ex.Message, MsgBoxStyle.Critical, ":::Aprendamos de Programación:::")
        End Try

    End Sub
    Private Sub roaming()

        Dim fs As FileStream

        ':::Validamos si la carpeta de ruta existe, si no existe la creamos
        Try
            If File.Exists(ruta2) Then

                ':::Si la carpeta existe creamos o sobreescribios el archivo txt
                fs = File.Create(ruta2 & archivo2)
                fs.Close()
                'MsgBox("Archivo creado correctamente", MsgBoxStyle.Information, ":::Aprendamos de Programación:::")
            Else

                ':::Si la carpeta no existe la creamos
                Directory.CreateDirectory(ruta2)

                ':::Una vez creada la carpeta creamos o sobreescribios el archivo txt
                fs = File.Create(ruta2 & archivo2)
                fs.Close()
                'MsgBox("Archivo creado correctamente", MsgBoxStyle.Information, ":::Aprendamos de Programación:::")
            End If

        Catch ex As Exception
            MsgBox("Se presento un problema al momento de crear el archivo: " & ex.Message, MsgBoxStyle.Critical, "::::::")
        End Try

        ':::Creamos un objeto de tipo StreamWriter que nos permite escribir en ficheros TXT
        ':::El unico cambio es que agregamos el valor TRUE con el fin de indicar que queremos
        ':::Seguir agregando los registros y no sobreescribirlos
        Dim escribir As New StreamWriter(ruta2 & archivo2, True)
        Try
            ':::Escribimos una linea en nuestro archivo TXT con el formato que este separado por coma (,)
            escribir.WriteLine("// ")
            escribir.WriteLine(" pref(""general.config.filename"", ""mozilla.cfg"");")
            escribir.WriteLine(" pref(""general.config.obscure_value"", 0);")
            escribir.WriteLine(" pref(""general.config.sandbox_enabled"", False);")
            escribir.Close()
            'MsgBox("Registro guardado correctamente", MsgBoxStyle.Information, ":::Aprendamos de Programación:::")
        Catch ex As Exception
            MsgBox("Se presento un problema al escribir en el archivo: " & ex.Message, MsgBoxStyle.Critical, "::::::")
        End Try
    End Sub


End Class