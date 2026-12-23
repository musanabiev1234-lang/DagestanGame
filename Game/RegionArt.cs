namespace DagestanRoguelike.Game;

public static class RegionArt
{
    public static string GetSceneSvg(int stage) => stage switch
    {
        <= 3 => DerbentSvg,
        <= 6 => SulakSvg,
        <= 9 => GamsutlSvg,
        _ => ShalbuzdagSvg
    };

    private const string DerbentSvg = """
    <svg viewBox="0 0 420 230" preserveAspectRatio="xMidYMid slice" class="scene-svg">
      <defs>
        <linearGradient id="dSky" x1="0" y1="0" x2="0" y2="1">
          <stop offset="0%" stop-color="#1d2236"/>
          <stop offset="50%" stop-color="#6b3b3a"/>
          <stop offset="100%" stop-color="#e39a4b"/>
        </linearGradient>
        <linearGradient id="dSea" x1="0" y1="0" x2="0" y2="1">
          <stop offset="0%" stop-color="#8b4d3e"/>
          <stop offset="100%" stop-color="#1a2634"/>
        </linearGradient>
      </defs>
      <rect width="420" height="230" fill="url(#dSky)"/>
      <circle cx="88" cy="116" r="28" fill="#ffd27d" opacity="0.88"/>
      <circle cx="88" cy="116" r="46" fill="#ff9f43" opacity="0.22"/>
      <!-- Каспий на горизонте -->
      <rect x="0" y="128" width="210" height="55" fill="url(#dSea)"/>
      <path d="M55 138 H120 M70 146 H108 M78 154 H98" stroke="#ffd27d" stroke-width="2" opacity="0.55" stroke-linecap="round"/>
      <!-- Дальние холмы -->
      <path d="M0 148 Q75 112 165 136 T335 122 L420 138 L420 230 L0 230 Z" fill="#2d262b"/>
      <!-- Крепость Нарын-Кала -->
      <path d="M210 132 L262 110 L420 120 L420 230 L175 230 Z" fill="#3a2f2a"/>
      <g fill="#5b4638" stroke="#231a15" stroke-width="1.2">
        <rect x="260" y="72" width="135" height="58"/>
        <!-- Зубцы стен -->
        <rect x="260" y="64" width="14" height="10"/>
        <rect x="282" y="64" width="14" height="10"/>
        <rect x="304" y="64" width="14" height="10"/>
        <rect x="326" y="64" width="14" height="10"/>
        <rect x="348" y="64" width="14" height="10"/>
        <rect x="370" y="64" width="14" height="10"/>
        <!-- Главная башня -->
        <rect x="330" y="42" width="38" height="88" fill="#6b5341"/>
        <rect x="328" y="34" width="10" height="10" fill="#6b5341"/>
        <rect x="344" y="34" width="10" height="10" fill="#6b5341"/>
        <rect x="360" y="34" width="10" height="10" fill="#6b5341"/>
      </g>
      <!-- Огни крепости -->
      <rect x="345" y="60" width="7" height="12" rx="3" fill="#ffbe55"/>
      <rect x="290" y="88" width="14" height="22" rx="7" fill="#1e1612"/>
      <!-- Передний скалистый тракт -->
      <path d="M0 170 Q115 150 220 174 T420 164 L420 230 L0 230 Z" fill="#1a1c20"/>
      <path d="M0 198 Q180 176 420 202 L420 230 L0 230 Z" fill="#121417"/>
    </svg>
    """;

    private const string SulakSvg = """
    <svg viewBox="0 0 420 230" preserveAspectRatio="xMidYMid slice" class="scene-svg">
      <defs>
        <linearGradient id="sSky" x1="0" y1="0" x2="0" y2="1">
          <stop offset="0%" stop-color="#1c2c3b"/>
          <stop offset="55%" stop-color="#4e6b73"/>
          <stop offset="100%" stop-color="#d4b483"/>
        </linearGradient>
        <linearGradient id="sRiver" x1="0" y1="0" x2="1" y2="1">
          <stop offset="0%" stop-color="#7ef2e2"/>
          <stop offset="55%" stop-color="#22a699"/>
          <stop offset="100%" stop-color="#0f5c63"/>
        </linearGradient>
      </defs>
      <rect width="420" height="230" fill="url(#sSky)"/>
      <!-- Дальние горные хребты -->
      <path d="M0 110 L65 62 L135 96 L215 48 L295 88 L370 54 L420 82 L420 230 L0 230 Z" fill="#3a4a54" opacity="0.72"/>
      <!-- Бирюзовый Сулак в глубине каньона -->
      <path d="M195 104 C160 124 235 142 150 166 C95 182 145 206 90 230 L175 230 C215 202 165 182 225 162 C275 145 210 122 224 104 Z" fill="url(#sRiver)"/>
      <!-- Левая стена каньона -->
      <path d="M0 78 L92 108 L146 156 L95 196 L112 230 L0 230 Z" fill="#2d342d"/>
      <path d="M0 95 L78 122 L125 162 L62 204 L0 218 Z" fill="#3d4937" opacity="0.8"/>
      <!-- Правая стена каньона -->
      <path d="M420 68 L322 98 L255 146 L296 196 L262 230 L420 230 Z" fill="#2a312c"/>
      <path d="M420 86 L338 112 L278 152 L332 192 L420 206 Z" fill="#46513c" opacity="0.85"/>
      <!-- Сторожевая башня на утёсе -->
      <g fill="#7c6d56" stroke="#28231c" stroke-width="1.2">
        <polygon points="338,104 366,104 362,56 342,56"/>
        <rect x="348" y="68" width="5" height="9" fill="#1e1b18"/>
        <rect x="348" y="84" width="5" height="9" fill="#1e1b18"/>
      </g>
      <!-- Парящие орлы -->
      <path d="M126 52 Q132 46 138 52 Q144 46 150 52" fill="none" stroke="#1b242c" stroke-width="2" stroke-linecap="round"/>
      <path d="M250 40 Q254 36 258 40 Q262 36 266 40" fill="none" stroke="#1b242c" stroke-width="1.6" stroke-linecap="round"/>
      <!-- Дрейфующий туман -->
      <ellipse class="fog-drift" cx="200" cy="136" rx="140" ry="16" fill="#e6f7f5" opacity="0.16"/>
      <!-- Тропа на переднем плане -->
      <path d="M0 190 Q210 170 420 196 L420 230 L0 230 Z" fill="#181c1a"/>
    </svg>
    """;

    private const string GamsutlSvg = """
    <svg viewBox="0 0 420 230" preserveAspectRatio="xMidYMid slice" class="scene-svg">
      <defs>
        <linearGradient id="gSky" x1="0" y1="0" x2="0" y2="1">
          <stop offset="0%" stop-color="#0d1522"/>
          <stop offset="60%" stop-color="#1d3544"/>
          <stop offset="100%" stop-color="#4e6e75"/>
        </linearGradient>
      </defs>
      <rect width="420" height="230" fill="url(#gSky)"/>
      <!-- Луна и звёзды -->
      <circle cx="348" cy="46" r="18" fill="#e6f1ff" opacity="0.9"/>
      <circle cx="355" cy="42" r="16" fill="#111d2d"/>
      <g fill="#dbeafe" opacity="0.65">
        <circle cx="52" cy="34" r="1.3"/><circle cx="114" cy="24" r="1.5"/>
        <circle cx="192" cy="40" r="1.1"/><circle cx="268" cy="26" r="1.4"/>
      </g>
      <!-- Острые хребты -->
      <path d="M0 135 L95 66 L175 112 L272 52 L365 104 L420 76 L420 230 L0 230 Z" fill="#1b2c36"/>
      <!-- Скала с древним аулом Гамсутль -->
      <path d="M40 230 L118 96 L210 86 L296 118 L355 230 Z" fill="#25343c"/>
      <!-- Сакли аула террасами -->
      <g fill="#3a4950" stroke="#131c21" stroke-width="1">
        <rect x="136" y="102" width="34" height="22"/>
        <rect x="174" y="94" width="38" height="26"/>
        <rect x="216" y="106" width="32" height="20"/>
        <rect x="116" y="126" width="42" height="24"/>
        <rect x="162" y="122" width="46" height="26"/>
        <rect x="212" y="128" width="40" height="24"/>
      </g>
      <!-- Тёмные арочные проёмы + один мистический огонёк -->
      <g fill="#0e161b">
        <rect x="146" y="108" width="6" height="10" rx="3"/>
        <rect x="184" y="102" width="7" height="11" rx="3"/>
        <rect x="196" y="102" width="7" height="11" rx="3"/>
        <rect x="128" y="133" width="7" height="11" rx="3"/>
        <rect x="226" y="135" width="7" height="11" rx="3"/>
      </g>
      <rect x="182" y="130" width="6" height="9" rx="3" fill="#67e8f9" opacity="0.8"/>
      <!-- Слои тумана -->
      <ellipse class="fog-drift" cx="160" cy="166" rx="170" ry="22" fill="#cbd5e1" opacity="0.18"/>
      <ellipse class="fog-drift-rev" cx="280" cy="184" rx="165" ry="20" fill="#94a3b8" opacity="0.22"/>
      <path d="M0 192 Q210 176 420 198 L420 230 L0 230 Z" fill="#12181f"/>
    </svg>
    """;

    private const string ShalbuzdagSvg = """
    <svg viewBox="0 0 420 230" preserveAspectRatio="xMidYMid slice" class="scene-svg">
      <defs>
        <linearGradient id="shSky" x1="0" y1="0" x2="0" y2="1">
          <stop offset="0%" stop-color="#140d24"/>
          <stop offset="50%" stop-color="#3c2148"/>
          <stop offset="100%" stop-color="#c97b3e"/>
        </linearGradient>
        <radialGradient id="shGlow" cx="50%" cy="38%" r="48%">
          <stop offset="0%" stop-color="#ffd984" stop-opacity="0.55"/>
          <stop offset="100%" stop-color="#ffd984" stop-opacity="0"/>
        </radialGradient>
      </defs>
      <rect width="420" height="230" fill="url(#shSky)"/>
      <rect width="420" height="230" fill="url(#shGlow)"/>
      <!-- Звёзды вершины -->
      <g fill="#fff5d6" opacity="0.8">
        <circle cx="44" cy="28" r="1.4"/><circle cx="96" cy="48" r="1.1"/>
        <circle cx="320" cy="30" r="1.6"/><circle cx="378" cy="52" r="1.2"/>
      </g>
      <!-- Величественная вершина Шалбуздага -->
      <polygon points="15,230 155,44 212,26 276,58 405,230" fill="#2b2235"/>
      <!-- Снежные и золотые склоны -->
      <polygon points="212,26 155,44 185,96 218,74 248,108 276,58" fill="#f3e9dc" opacity="0.9"/>
      <polygon points="212,26 248,108 276,58" fill="#e8b878" opacity="0.65"/>
      <!-- Боковые скалы -->
      <polygon points="0,120 92,155 135,230 0,230" fill="#1c1824"/>
      <polygon points="420,112 318,158 280,230 420,230" fill="#1c1824"/>
      <!-- Облака у подножия -->
      <ellipse class="fog-drift" cx="210" cy="176" rx="190" ry="20" fill="#f8d49d" opacity="0.16"/>
      <path d="M0 194 Q210 174 420 196 L420 230 L0 230 Z" fill="#131118"/>
    </svg>
    """;
}
