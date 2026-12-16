namespace DictionaryApp

open System
open System.Windows.Forms

module Program =

    [<STAThread>]
    [<EntryPoint>]
    let main _argv =
        Application.SetHighDpiMode(HighDpiMode.SystemAware) |> ignore
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(false)

        Application.Run(new MainForm())
        0
