// Globální "using" platí pro celý projekt - nemusíš je psát do každého souboru.
global using System.Globalization;
global using System.Text;
global using UcimeCSharp.Spolecne;

// Kontroly testují buď TVOJE cvičení, nebo vzorová řešení (konfigurace "Reseni").
#if RESENI
global using Cv01 = UcimeCSharp.Reseni.Cv01;
global using Cv02 = UcimeCSharp.Reseni.Cv02;
global using Cv03 = UcimeCSharp.Reseni.Cv03;
global using Cv04 = UcimeCSharp.Reseni.Cv04;
global using Cv05 = UcimeCSharp.Reseni.Cv05;
global using Cv06 = UcimeCSharp.Reseni.Cv06;
global using Cv07 = UcimeCSharp.Reseni.Cv07;
global using Cv08 = UcimeCSharp.Reseni.Cv08;
global using Cv09 = UcimeCSharp.Reseni.Cv09;
global using Cv10 = UcimeCSharp.Reseni.Cv10;
global using Cv11 = UcimeCSharp.Reseni.Cv11;
global using Cv12 = UcimeCSharp.Reseni.Cv12;
global using Cv13 = UcimeCSharp.Reseni.Cv13;
global using Cv14 = UcimeCSharp.Reseni.Cv14;
#else
global using Cv01 = UcimeCSharp.Cviceni.Cv01;
global using Cv02 = UcimeCSharp.Cviceni.Cv02;
global using Cv03 = UcimeCSharp.Cviceni.Cv03;
global using Cv04 = UcimeCSharp.Cviceni.Cv04;
global using Cv05 = UcimeCSharp.Cviceni.Cv05;
global using Cv06 = UcimeCSharp.Cviceni.Cv06;
global using Cv07 = UcimeCSharp.Cviceni.Cv07;
global using Cv08 = UcimeCSharp.Cviceni.Cv08;
global using Cv09 = UcimeCSharp.Cviceni.Cv09;
global using Cv10 = UcimeCSharp.Cviceni.Cv10;
global using Cv11 = UcimeCSharp.Cviceni.Cv11;
global using Cv12 = UcimeCSharp.Cviceni.Cv12;
global using Cv13 = UcimeCSharp.Cviceni.Cv13;
global using Cv14 = UcimeCSharp.Cviceni.Cv14;
#endif
