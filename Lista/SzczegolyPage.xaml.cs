using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lista;

[QueryProperty(nameof(RzeczId), "id")]
public partial class SzczegolyPage : ContentPage
{
    public string RzeczId { get; set; } = "";

    public SzczegolyPage()
    {
        InitializeComponent();
    }
}