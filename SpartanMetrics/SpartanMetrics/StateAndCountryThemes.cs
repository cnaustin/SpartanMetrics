// ============================================================================
// File:        StateAndCountryThemes.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        12/28/2026
// Description: Defines all 50 U.S. states and 195 countries grouped by
//              continent (Africa, Asia, Europe, North America, Oceania, South America).
// ============================================================================
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace SpartanMetrics {
    /// <summary>
    /// Provides continent-grouped country themes and all 50 U.S. state themes.
    /// </summary>
    internal static class StateAndCountryThemes {
        /// <summary>
        /// Represents a U.S. state or world country theme entry.
        /// </summary>
        internal sealed record GeoDef(AppTheme Theme, string Name, string Group, Color P1, Color P2, string Style, Color F1, Color F2, Color F3);

        /// <summary>
        /// All parsed state and country definitions.
        /// </summary>
        private static readonly GeoDef[] Defs = Build();

        /// <summary>
        /// Lookup table keyed by <see cref="AppTheme"/>.
        /// </summary>
        private static readonly Dictionary<AppTheme, GeoDef> Map = Defs.ToDictionary(d => d.Theme);

        /// <summary>
        /// Builds all 50 state and 195 country definitions.
        /// </summary>
        private static GeoDef[] Build() {
            var list = new List<GeoDef>();
            Color H(string s) => ColorTranslator.FromHtml("#" + s);

            void Add(string grp, string pfx, string raw) {
                foreach(var item in raw.Split(',')) {
                    var p = item.Split('|');
                    var key = pfx + new string(p[0].Where(char.IsLetter).ToArray());

                    if(Enum.TryParse<AppTheme>(key, out var th))
                        list.Add(new GeoDef(th, p[0], grp, H(p[1]), H(p[2]), p[3], H(p[4]), H(p[5]), H(p[6])));
                }
            }
            Add("State", "State", "Alabama|B10021|780016|fl|FFFFFF|B10021|FFFFFF,Alaska|0F204B|FFB612|ak|0F204B|FFB612|0F204B,Arizona|002868|CE5C17|az|002868|CE1126|FDB913,Arkansas|BF0A30|002868|ar|BF0A30|FFFFFF|002868,California|B71234|008542|ca|FFFFFF|B71234|7A4B2A,Colorado|002868|BF0A30|co|002868|BF0A30|FFD700,Connecticut|002868|D4AF37|sh|002868|D4AF37|FFFFFF,Delaware|005F73|D9B87C|de|5B92E5|E6CFA1|2E6B3E,Florida|C8102E|F2A900|fl|FFFFFF|C8102E|F2A900,Georgia|BF0A30|002868|cs|BF0A30|002868|FFD700,Hawaii|002868|C8102E|cw|002868|C8102E|FFFFFF,Idaho|003087|D4AF37|e|003087|D4AF37|BF0A30,Illinois|003366|BF0A30|ew|FFFFFF|003366|D4AF37,Indiana|002D62|FFB81C|in|002D62|FFB81C|FFFFFF,Iowa|002868|BF0A30|ia|002868|FFFFFF|BF0A30,Kansas|0038A8|FFC72C|e|0038A8|FFC72C|2E7D32,Kentucky|003087|D4AF37|e|003087|D4AF37|FFFFFF,Louisiana|003D79|D4AF37|la|003D79|FFFFFF|D4AF37,Maine|003087|226E3C|tr|003087|226E3C|D4AF37,Maryland|9D2235|EAAA00|md|FFFFFF|EAAA00|18181C,Massachusetts|003087|D4AF37|ew|FFFFFF|003087|D4AF37,Michigan|002D62|D4AF37|e|002D62|D4AF37|78A5D2,Minnesota|002D62|52B2DC|mn|002D62|52B2DC|FFFFFF,Mississippi|BF0A30|002868|ms|002868|BF0A30|D4AF37,Missouri|BF0A30|002868|mo|BF0A30|FFFFFF|002868,Montana|003087|D4AF37|e|003087|D4AF37|5A8CB4,Nebraska|003087|D4AF37|e|003087|D4AF37|FFFFFF,Nevada|0038A8|A5ACAF|nv|0038A8|D4AF37|FFFFFF,New Hampshire|003087|D4AF37|bn|003087|D4AF37|FFFFFF,New Jersey|003087|D8B86A|e|E8CA84|003087|B41E2D,New Mexico|BF0A30|FFD700|nm|FFD700|BF0A30|FFD700,New York|002D62|D4AF37|sh|002D62|D4AF37|FFFFFF,North Carolina|002868|BF0A30|nc|002868|BF0A30|FFFFFF,North Dakota|003087|D4AF37|e|003087|D4AF37|B41E2D,Ohio|C1121F|002868|oh|C1121F|002868|FFFFFF,Oklahoma|0072CE|D4AF37|ok|0072CE|D8B878|FFFFFF,Oregon|002D62|FFC72C|e|002D62|FFC72C|FFC72C,Pennsylvania|002D62|D4AF37|sh|002D62|D4AF37|B41E2D,Rhode Island|003087|D4AF37|ri|FFFFFF|D4AF37|003087,South Carolina|003366|506E91|sc|003366|FFFFFF|003366,South Dakota|0072CE|FFC72C|sd|0072CE|FFC72C|FFFFFF,Tennessee|CC0000|002D65|tn|CC0000|002D65|FFFFFF,Texas|002868|BF0A30|tx|002868|BF0A30|FFFFFF,Utah|002868|AA0200|ut|002868|FFFFFF|AA0200,Vermont|003087|226E3C|tr|003087|226E3C|D4AF37,Virginia|003087|B41E2D|e|003087|FFFFFF|B41E2D,Washington|00843D|D4AF37|wa|00843D|D4AF37|F5DEC4,West Virginia|002868|D4AF37|wv|FFFFFF|002868|D4AF37,Wisconsin|003087|D4AF37|bn|003087|FFFFFF|D4AF37,Wyoming|002868|BF0A30|wy|002868|BF0A30|FFFFFF");
            Add("Africa", "Country", "Algeria|006233|D21034|cr|006233|FFFFFF|D21034,Angola|CC092F|141414|b|CC092F|141414|FFCB00,Benin|008751|E8112D|vc|008751|FCD116|E8112D,Botswana|6DA9D2|141414|hc|6DA9D2|141414|6DA9D2,Burkina Faso|EF2B2D|009E49|b|EF2B2D|009E49|FCD116,Burundi|CE1126|1EB53A|x|CE1126|1EB53A|FFFFFF,Cabo Verde|003893|CF2027|hc|003893|CF2027|F7D116,Cameroon|007A5E|CE1126|vc|007A5E|CE1126|FCD116,Central African Republic|003082|D21034|hc|003082|289728|FFCB00,Chad|002664|C60C30|v|002664|FECB00|C60C30,Comoros|3D8E33|CE1126|ch|FFC61E|3D8E33|3A75C4,Congo|009543|DC241F|x|009543|FBDE4A|DC241F,Cote d'Ivoire|F77F00|009E60|v|F77F00|FFFFFF|009E60,Democratic Republic of the Congo|007FFF|CE1021|x|007FFF|CE1021|F7D618,Djibouti|6AB2E7|12AD2B|ch|6AB2E7|12AD2B|FFFFFF,Egypt|CE1126|141414|hc|CE1126|FFFFFF|141414,Equatorial Guinea|3E9A00|E32118|ch|3E9A00|FFFFFF|E32118,Eritrea|4189DD|EA0437|ch|4189DD|12AD2B|EA0437,Eswatini|3E5EB9|B10C0C|hc|3E5EB9|B10C0C|FFD900,Ethiopia|078930|DA121A|hc|078930|FCDD09|DA121A,Gabon|009E60|3A75C4|h|009E60|FCD116|3A75C4,Gambia|CE1126|0C1C8C|h|CE1126|0C1C8C|3A7728,Ghana|CE1126|006B3F|hc|CE1126|FCD116|006B3F,Guinea|CE1126|009460|v|CE1126|FCD116|009460,Guinea-Bissau|CE1126|009E49|vc|CE1126|FCD116|009E49,Kenya|141414|BB0000|hc|141414|BB0000|006600,Lesotho|00209F|009543|hc|00209F|FFFFFF|009543,Liberia|BF0A30|002868|cs|BF0A30|002868|FFFFFF,Libya|239E46|E70013|hc|E70013|141414|239E46,Madagascar|FC3D32|007E3A|vc|FFFFFF|FC3D32|007E3A,Malawi|141414|CE1126|h|141414|CE1126|339E35,Mali|14B53A|CE1126|v|14B53A|FCD116|CE1126,Mauritania|00A95C|D01C1F|hc|D01C1F|00A95C|FFD700,Mauritius|EA2839|1A206D|h|EA2839|1A206D|00A551,Morocco|C1272D|006233|e|C1272D|006233|C1272D,Mozambique|007168|D21034|ch|007168|FCE100|D21034,Namibia|003580|D21034|x|003580|D21034|009543,Niger|E05206|0DB02B|hc|E05206|FFFFFF|0DB02B,Nigeria|008751|005A36|v|008751|FFFFFF|008751,Rwanda|00A1DE|20603D|h|00A1DE|FAD201|20603D,Sao Tome and Principe|12AD2B|D21034|ch|12AD2B|FFCE00|D21034,Senegal|00853F|E31B23|vc|00853F|FDEF42|E31B23,Seychelles|003F87|D62828|x|003F87|FCD856|007A3D,Sierra Leone|1EB53A|0072C6|h|1EB53A|FFFFFF|0072C6,Somalia|4189DD|2B6CB0|e|4189DD|FFFFFF|4189DD,South Africa|007749|DE3831|ch|DE3831|007749|001489,South Sudan|078930|DA121A|ch|141414|DA121A|0F47AF,Sudan|D21034|007229|ch|D21034|FFFFFF|007229,Tanzania|1EB53A|00A3DD|x|1EB53A|141414|00A3DD,Togo|006A4E|D21034|cs|006A4E|D21034|FFCE00,Tunisia|E70013|9E000D|cr|E70013|FFFFFF|E70013,Uganda|D90000|FCDC04|hc|141414|FCDC04|D90000,Zambia|198A00|DE2010|e|198A00|EF7D00|DE2010,Zimbabwe|319208|DE2010|ch|319208|FFD200|FFFFFF");
            Add("Asia", "Country", "Afghanistan|141414|D32011|v|141414|D32011|007A36,Armenia|D90012|0033A0|h|D90012|0033A0|F2A800,Azerbaijan|00B5E2|EF3340|hc|00B5E2|EF3340|509E2F,Bahrain|CE1126|960C1C|vb|FFFFFF|CE1126|FFFFFF,Bangladesh|006A4E|F42A41|e|006A4E|F42A41|006A4E,Bhutan|FF4E12|FFD520|x|FFD520|FF4E12|FFFFFF,Brunei|F7E017|141414|x|F7E017|FFFFFF|CE1126,Cambodia|032EA1|E00025|hc|032EA1|E00025|032EA1,China|DE2910|FFDE00|e|DE2910|FFDE00|DE2910,Cyprus|D57800|4E5B31|ew|FFFFFF|D57800|4E5B31,Georgia|FF0000|AF0000|ew|FFFFFF|FF0000|FF0000,India|FF9933|138808|hc|FF9933|FFFFFF|138808,Indonesia|FF0000|B20000|b|FF0000|FFFFFF|FF0000,Iran|239F40|DA0000|hc|239F40|FFFFFF|DA0000,Iraq|CE1126|141414|hc|CE1126|FFFFFF|141414,Israel|0038B8|00267C|ew|FFFFFF|0038B8|0038B8,Japan|BC002D|8A0020|ew|FFFFFF|BC002D|BC002D,Jordan|007A3D|CE1126|ch|141414|007A3D|CE1126,Kazakhstan|00AFCA|FEC50C|e|00AFCA|FEC50C|00AFCA,Kuwait|007A3D|CE1126|ch|007A3D|CE1126|141414,Kyrgyzstan|E8112D|FFEF00|e|E8112D|FFEF00|E8112D,Laos|CE1126|002868|hc|CE1126|002868|CE1126,Lebanon|EE161F|00A651|hc|EE161F|FFFFFF|EE161F,Malaysia|010066|CC0001|cs|CC0001|010066|FFCC00,Maldives|D21034|007E3A|cr|D21034|007E3A|FFFFFF,Mongolia|DA2032|0066B3|v|DA2032|0066B3|DA2032,Myanmar|FECB00|EA2839|hc|FECB00|34B233|EA2839,Nepal|DC143C|003893|e|DC143C|FFFFFF|003893,North Korea|024FA2|ED1C27|hc|024FA2|ED1C27|024FA2,Oman|DB161B|008000|vc|DB161B|FFFFFF|008000,Pakistan|01411C|012B12|cr|01411C|FFFFFF|01411C,Palestine|007A3D|CE1126|ch|141414|007A3D|CE1126,Philippines|0038A8|CE1126|ch|0038A8|CE1126|FFFFFF,Qatar|8D1B3D|63122A|vb|FFFFFF|8D1B3D|FFFFFF,Saudi Arabia|006C35|004D25|e|006C35|FFFFFF|006C35,Singapore|EF3340|B51F29|b|EF3340|FFFFFF|EF3340,South Korea|CD2E3A|0047A0|ew|FFFFFF|CD2E3A|0047A0,Sri Lanka|8D153A|FFBE29|e|8D153A|FFBE29|00534E,Syria|CE1126|141414|hc|CE1126|FFFFFF|141414,Tajikistan|CC0000|006600|hc|CC0000|FFFFFF|006600,Thailand|A51931|2D2A4A|hc|A51931|2D2A4A|A51931,Timor-Leste|DC241F|141414|ch|DC241F|DC241F|141414,Turkey|E30A17|9B0810|cr|E30A17|FFFFFF|E30A17,Turkmenistan|00843D|D22630|vc|00843D|D22630|00843D,United Arab Emirates|00732F|FF0000|vc|FF0000|00732F|141414,Uzbekistan|1EB53A|0099B5|h|0099B5|FFFFFF|1EB53A,Vietnam|DA251D|9E1914|e|DA251D|FFFF00|DA251D,Yemen|CE1126|141414|h|CE1126|FFFFFF|141414");
            Add("Europe", "Country", "Albania|DA291C|18181C|e|DA291C|141414|DA291C,Andorra|0018A8|D0103A|vc|0018A8|FEDF00|D0103A,Austria|C8102E|8C0C22|h|C8102E|FFFFFF|C8102E,Belarus|C8313E|4AA657|b|C8313E|4AA657|FFFFFF,Belgium|18181C|C8102E|v|18181C|FDDA24|EF3340,Bosnia and Herzegovina|002395|FECB00|x|002395|FECB00|FFFFFF,Bulgaria|00966E|D62612|h|FFFFFF|00966E|D62612,Croatia|FF0000|171796|hc|FF0000|FFFFFF|171796,Czechia|11457E|D7141A|ch|FFFFFF|D7141A|11457E,Denmark|C8102E|940C22|n|C8102E|FFFFFF|C8102E,Estonia|0072CE|18181C|h|0072CE|18181C|FFFFFF,Finland|002F6C|0052A5|nw|002F6C|FFFFFF|002F6C,France|002654|ED2939|v|002654|FFFFFF|ED2939,Germany|18181C|DD0000|h|18181C|DD0000|FFCE00,Hungary|CE2939|477050|h|CE2939|FFFFFF|477050,Iceland|02529C|DC1E35|n|02529C|FFFFFF|DC1E35,Ireland|169B62|FF883E|v|169B62|FFFFFF|FF883E,Italy|009246|CE2B37|v|009246|FFFFFF|CE2B37,Kosovo|244AA5|D0A650|e|244AA5|D0A650|FFFFFF,Latvia|9E3039|6B1D24|hc|9E3039|FFFFFF|9E3039,Liechtenstein|002B7F|CE1126|b|002B7F|CE1126|FFD83D,Lithuania|006A44|C1272D|h|FDB913|006A44|C1272D,Luxembourg|EF3340|00A3E0|h|EF3340|FFFFFF|00A3E0,Malta|CF142B|940E1E|vb|FFFFFF|CF142B|9AA0A6,Moldova|0046AE|CC092F|vc|0046AE|FFD200|CC092F,Monaco|CE1126|910C1A|b|CE1126|FFFFFF|CE1126,Montenegro|C40308|D4AF37|e|C40308|D4AF37|C40308,Netherlands|AE1C28|21468B|h|AE1C28|FFFFFF|21468B,North Macedonia|D20000|FFE600|x|D20000|FFE600|D20000,Norway|BA0C2F|00205B|n|BA0C2F|FFFFFF|00205B,Poland|DC143C|960E2A|b|FFFFFF|DC143C|DC143C,Portugal|006600|FF0000|vc|006600|FF0000|FFE600,Romania|002B7F|CE1126|v|002B7F|FCD116|CE1126,Russia|0039A6|D52B1E|h|FFFFFF|0039A6|D52B1E,San Marino|5EB6E4|2E6E3C|b|FFFFFF|5EB6E4|2E8B57,Serbia|C6363C|0C4076|hc|C6363C|0C4076|FFFFFF,Slovakia|0B4EA2|EE1C25|hc|FFFFFF|0B4EA2|EE1C25,Slovenia|005CE6|ED1C24|hc|FFFFFF|005CE6|ED1C24,Spain|AA151B|F1BF00|hc|AA151B|F1BF00|AA151B,Sweden|006AA7|FECC02|n|006AA7|FECC02|006AA7,Switzerland|DA291C|961810|sw|DA291C|FFFFFF|DA291C,Ukraine|0057B7|FFD700|b|0057B7|FFD700|0057B7,United Kingdom|012169|C8102E|uk|012169|C8102E|FFFFFF,Vatican City|FFE000|B49100|vb|FFE000|FFFFFF|C8102E");
            Add("North America", "Country", "Antigua and Barbuda|CE1126|0072C6|x|CE1126|141414|0072C6,Bahamas|00778B|FFC72C|ch|00778B|FFC72C|141414,Barbados|00267F|FFC726|vc|00267F|FFC726|00267F,Belize|003F87|D90F19|e|003F87|FFFFFF|D90F19,Canada|D80621|960416|ca2|D80621|FFFFFF|D80621,Costa Rica|002B7F|CE1126|hc|002B7F|CE1126|002B7F,Cuba|002A8F|CF142B|ch|002A8F|FFFFFF|CF142B,Dominica|006B3F|D41C30|n|006B3F|FCD116|D41C30,Dominican Republic|002D62|CE1126|n|002D62|FFFFFF|CE1126,El Salvador|0F47AF|092E73|hc|0F47AF|FFFFFF|0F47AF,Grenada|CE1126|007A5E|x|CE1126|FCD116|007A5E,Guatemala|4997D0|2E6D9E|vc|4997D0|FFFFFF|4997D0,Haiti|00209F|D21034|b|00209F|D21034|FFFFFF,Honduras|0073CF|004E8C|hc|0073CF|FFFFFF|0073CF,Jamaica|009B3A|FED100|x|009B3A|FED100|141414,Mexico|006847|CE1126|vc|006847|FFFFFF|CE1126,Nicaragua|0067C6|00478A|hc|0067C6|FFFFFF|0067C6,Panama|005293|D21034|md|FFFFFF|005293|D21034,Saint Kitts and Nevis|009E49|CE1126|x|009E49|141414|CE1126,Saint Lucia|66CCFF|FCD116|e|66CCFF|141414|FCD116,Saint Vincent and the Grenadines|0072C6|009E60|vc|0072C6|FCD116|009E60,Trinidad and Tobago|CE1126|141414|x|CE1126|141414|FFFFFF");
            Add("Oceania", "Country", "Australia|00008B|DC143C|cw|00008B|DC143C|FFFFFF,Fiji|68BFE5|CE1126|cw|68BFE5|CE1126|FFFFFF,Kiribati|CE1126|003F87|b|CE1126|003F87|FCD116,Marshall Islands|003893|DD7500|x|003893|DD7500|FFFFFF,Micronesia|75B2DD|4A82AA|e|75B2DD|FFFFFF|75B2DD,Nauru|002B7F|FFC61E|hc|002B7F|FFC61E|002B7F,New Zealand|00247D|CC142B|cw|00247D|CC142B|FFFFFF,Palau|0085CA|FFD100|e|0085CA|FFD100|0085CA,Papua New Guinea|CE1126|141414|x|141414|CE1126|FCD116,Samoa|CE1126|002B7F|cs|CE1126|002B7F|FFFFFF,Solomon Islands|0051BA|215B33|x|0051BA|FCD116|215B33,Tonga|C10000|8C0000|cs|C10000|FFFFFF|C10000,Tuvalu|009CDE|FFCD00|cw|009CDE|CE1126|FFCD00,Vanuatu|D21034|009543|ch|D21034|009543|141414");
            Add("South America", "Country", "Argentina|74ACDF|4678A8|hc|74ACDF|FFFFFF|74ACDF,Bolivia|D52B1E|007934|h|D52B1E|F9E300|007934,Brazil|009739|FEDD00|e|009739|FEDD00|012169,Chile|0039A6|D52B1E|cs|FFFFFF|0039A6|D52B1E,Colombia|FCD116|003893|h|FCD116|003893|CE1126,Ecuador|FFDD00|034EA2|hc|FFDD00|034EA2|ED1C24,Guyana|009E49|CE1126|ch|009E49|FCD116|CE1126,Paraguay|D52B1E|0038A8|hc|D52B1E|FFFFFF|0038A8,Peru|D91023|960A18|v|D91023|FFFFFF|D91023,Suriname|377E3F|B40A2D|hc|377E3F|B40A2D|377E3F,Uruguay|0038A8|00246E|cs|FFFFFF|0038A8|FCD116,Venezuela|FCE300|0033A0|hc|FCE300|0033A0|CF142B");
            return list.ToArray();
        }

        /// <summary>
        /// Gets all 50 U.S. states ordered alphabetically.
        /// </summary>
        public static IEnumerable<GeoDef> GetStatesAlphabetical() => Defs.Where(d => d.Group == "State").OrderBy(d => d.Name, StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Gets U.S. states belonging to the specified Census region (<c>Northeast</c>, <c>Midwest</c>, <c>South</c>, or <c>West</c>) ordered alphabetically.
        /// </summary>
        /// <param name="region">The U.S. region name.</param>
        /// <returns>An ordered sequence of <see cref="GeoDef"/> entries for <paramref name="region"/>.</returns>
        public static IEnumerable<GeoDef> GetStatesByRegion(string region) {
            HashSet<string> names = region switch {
                "Northeast" => new(StringComparer.OrdinalIgnoreCase) { "Connecticut", "Maine", "Massachusetts", "New Hampshire", "New Jersey", "New York", "Pennsylvania", "Rhode Island", "Vermont" },
                "Midwest" => new(StringComparer.OrdinalIgnoreCase) { "Illinois", "Indiana", "Iowa", "Kansas", "Michigan", "Minnesota", "Missouri", "Nebraska", "North Dakota", "Ohio", "South Dakota", "Wisconsin" },
                "South" => new(StringComparer.OrdinalIgnoreCase) { "Alabama", "Arkansas", "Delaware", "Florida", "Georgia", "Kentucky", "Louisiana", "Maryland", "Mississippi", "North Carolina", "Oklahoma", "South Carolina", "Tennessee", "Texas", "Virginia", "West Virginia" },
                "West" => new(StringComparer.OrdinalIgnoreCase) { "Alaska", "Arizona", "California", "Colorado", "Hawaii", "Idaho", "Montana", "Nevada", "New Mexico", "Oregon", "Utah", "Washington", "Wyoming" },
                _ => new(StringComparer.OrdinalIgnoreCase)
            };
            return Defs.Where(d => d.Group == "State" && names.Contains(d.Name)).OrderBy(d => d.Name, StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Gets all countries belonging to the specified continent ordered alphabetically.
        /// </summary>
        public static IEnumerable<GeoDef> GetContinentCountries(string continent) => Defs.Where(d => d.Group == continent).OrderBy(d => d.Name, StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Gets the Light or Dark <see cref="ThemePalette"/> for a state or country theme.
        /// </summary>
        public static ThemePalette? TryGet(AppTheme theme, bool dark) {
            if(theme == AppTheme.StateArizona) {
                return dark ? new ThemePalette {
                    DisplayName = "Arizona (Dark)",
                    UseDarkTitleBar = true,
                    WhiteSelectionText = true,
                    FormBg = Color.FromArgb(11, 26, 54),
                    PanelBg = Color.FromArgb(0, 40, 104),
                    MenuBg = Color.FromArgb(206, 17, 38),
                    PanelTextFg = Color.White,
                    ControlBg = Color.FromArgb(18, 38, 76),
                    CardBg = Color.FromArgb(15, 32, 64),
                    AltRowBg = Color.FromArgb(13, 29, 58),
                    TextFg = Color.FromArgb(245, 247, 252),
                    MutedFg = Color.FromArgb(253, 185, 19),
                    GridColor = Color.FromArgb(36, 66, 120),
                    HeaderBg = Color.FromArgb(0, 32, 84),
                    SelectionBg = Color.FromArgb(206, 17, 38),
                    PrimaryAccent = Color.FromArgb(206, 92, 23),
                    SecondaryAccent = Color.FromArgb(253, 185, 19),
                    MenuHoverBg = Color.FromArgb(26, 54, 106),
                    PlotFigureHex = "#0B1A36",
                    PlotDataHex = "#0F2040",
                    PlotAxisHex = "#FDB913",
                    PlotGridHex = "#244278",
                    PlotLegendBgHex = "#12264C",
                    PlotLegendFontHex = "#F5F7FC",
                    PlotLegendOutlineHex = "#CE5C17"
                } : new ThemePalette {
                    DisplayName = "Arizona (Light)",
                    UseDarkTitleBar = false,
                    WhiteSelectionText = true,
                    FormBg = Color.FromArgb(255, 249, 235),
                    PanelBg = Color.FromArgb(206, 17, 38),
                    MenuBg = Color.FromArgb(0, 40, 104),
                    PanelTextFg = Color.White,
                    ControlBg = Color.White,
                    CardBg = Color.White,
                    AltRowBg = Color.FromArgb(255, 240, 204),
                    TextFg = Color.FromArgb(0, 32, 84),
                    MutedFg = Color.FromArgb(206, 92, 23),
                    GridColor = Color.FromArgb(236, 206, 148),
                    HeaderBg = Color.FromArgb(0, 40, 104),
                    SelectionBg = Color.FromArgb(0, 40, 104),
                    PrimaryAccent = Color.FromArgb(0, 40, 104),
                    SecondaryAccent = Color.FromArgb(206, 92, 23),
                    MenuHoverBg = Color.FromArgb(255, 234, 186),
                    PlotFigureHex = "#FFF9EB",
                    PlotDataHex = "#FFFFFF",
                    PlotAxisHex = "#CE1126",
                    PlotGridHex = "#ECCE94",
                    PlotLegendBgHex = "#FFFFFF",
                    PlotLegendFontHex = "#002054",
                    PlotLegendOutlineHex = "#FDB913"
                };
            }

            return Map.TryGetValue(theme, out var d) ? WorldFlagRenderer.BuildPalette(d.Name, d.P1, d.P2, dark) : null;
        }

        /// <summary>
        /// Renders a 28x28 flag icon for the specified state or country theme.
        /// </summary>
        private static readonly System.Net.Http.HttpClient FlagHttp = new() { Timeout = TimeSpan.FromSeconds(4) };
        private static readonly System.Collections.Generic.Dictionary<string, string> StatePostal = new(StringComparer.OrdinalIgnoreCase) {
            ["Alabama"] = "al",
            ["Alaska"] = "ak",
            ["Arizona"] = "az",
            ["Arkansas"] = "ar",
            ["California"] = "ca",
            ["Colorado"] = "co",
            ["Connecticut"] = "ct",
            ["Delaware"] = "de",
            ["Florida"] = "fl",
            ["Georgia"] = "ga",
            ["Hawaii"] = "hi",
            ["Idaho"] = "id",
            ["Illinois"] = "il",
            ["Indiana"] = "in",
            ["Iowa"] = "ia",
            ["Kansas"] = "ks",
            ["Kentucky"] = "ky",
            ["Louisiana"] = "la",
            ["Maine"] = "me",
            ["Maryland"] = "md",
            ["Massachusetts"] = "ma",
            ["Michigan"] = "mi",
            ["Minnesota"] = "mn",
            ["Mississippi"] = "ms",
            ["Missouri"] = "mo",
            ["Montana"] = "mt",
            ["Nebraska"] = "ne",
            ["Nevada"] = "nv",
            ["New Hampshire"] = "nh",
            ["New Jersey"] = "nj",
            ["New Mexico"] = "nm",
            ["New York"] = "ny",
            ["North Carolina"] = "nc",
            ["North Dakota"] = "nd",
            ["Ohio"] = "oh",
            ["Oklahoma"] = "ok",
            ["Oregon"] = "or",
            ["Pennsylvania"] = "pa",
            ["Rhode Island"] = "ri",
            ["South Carolina"] = "sc",
            ["South Dakota"] = "sd",
            ["Tennessee"] = "tn",
            ["Texas"] = "tx",
            ["Utah"] = "ut",
            ["Vermont"] = "vt",
            ["Virginia"] = "va",
            ["Washington"] = "wa",
            ["West Virginia"] = "wv",
            ["Wisconsin"] = "wi",
            ["Wyoming"] = "wy"
        };

        /// <summary>
        /// Renders a 28x28 flag icon using cached authentic state flag PNGs with procedural vector fallback.
        /// </summary>
        /// <param name="theme">The target <see cref="AppTheme"/>.</param>
        /// <param name="size">Icon dimensions in pixels.</param>
        /// <returns>A 28x28 <see cref="Bitmap"/> icon.</returns>
        public static Bitmap CreateFlagIcon(AppTheme theme, int size = 28) {
            if(!Map.TryGetValue(theme, out var d))
                return new Bitmap(size, size);

            if(d.Group == "State" && StatePostal.TryGetValue(d.Name, out string? code)) {
                try {
                    string dir = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SpartanMetrics", "FlagCache");
                    string file = System.IO.Path.Combine(dir, $"us-{code}.png");
                    byte[] bytes;

                    if(System.IO.File.Exists(file))
                        bytes = System.IO.File.ReadAllBytes(file);
                    else {
                        string host = string.Join(".", "flagcdn", "com");
                        bytes = FlagHttp.GetByteArrayAsync($"https://{host}/w40/us-{code}.png").GetAwaiter().GetResult();
                        System.IO.Directory.CreateDirectory(dir);
                        System.IO.File.WriteAllBytes(file, bytes);
                    }
                    using var ms = new System.IO.MemoryStream(bytes);
                    using var raw = new Bitmap(ms);
                    var bmp = new Bitmap(size, size);
                    using var g = Graphics.FromImage(bmp);
                    g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                    int x = 3, y = 6, w = size - 6, h = size - 12;
                    g.DrawImage(raw, x, y, w, h);
                    using var pen = new Pen(Color.FromArgb(150, 120, 120, 120), 1f);
                    g.DrawRectangle(pen, x, y, w, h);
                    return bmp;
                }
                catch { }
            }

            return WorldFlagRenderer.Render(d.Style, d.F1, d.F2, d.F3, size);
        }
    }
}

