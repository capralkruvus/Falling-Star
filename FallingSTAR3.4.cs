IMyShipController _controller;
List<IMyCameraBlock> _fsCameras = new List<IMyCameraBlock>();
IMySoundBlock _siren;
IMyTextPanel _lcd;
List<IMyThrust> _thrusters = new List<IMyThrust>();
List<IMyGyro> _gyros = new List<IMyGyro>();
ThrustDirectionCalculator _thrustCalculator;



readonly Vector3D[] _baseDirection = new Vector3D[3]
{
	Vector3D.Right,
	Vector3D.Up,
	Vector3D.Backward,
};

int _ionThrusters = 0;
int _atmoThrusters = 0;
int _hydroThrusters = 0;

bool _prevSpaceMode = false;
const double BRAKE_EPS = 0.5; 

//Gravity Max
double GravHeightForScript = 0;

//Add opimize
Dictionary<string, double> _thrustByDirCache = new Dictionary<string, double>
{
    {"Up", 0}, {"Down", 0}, {"Left", 0}, {"Right", 0}, {"Forward", 0}, {"Backward", 0}
};
double _thrustByDirCacheTimer = 0;
const double THRUST_CACHE_REFRESH = 0.5;
static Vector3D ThrustDir(IMyThrust t) => -t.WorldMatrix.Forward;

// КЭШ РАДИУСА ПЛАНЕТЫ И ПОВЕРХНОСТНОЙ ГРАВИТАЦИИ
double _cachedRsea = 0;          // радиус планеты от уровня моря(const)
double _cachedG0 = 0;            // гравитация на поверхности(const)
double _planetCacheTimer = 0;
const double PLANET_CACHE_REFRESH = 5.0;   // обновляем раз в 5 сек

double _batteryInfoCacheTimer = 0;
string _batteryInfoCache = "";
const double BATTERY_CACHE_REFRESH = 2.0;

double _reactorInfoCacheTimer = 0;
int _reactorCountCache = 0;
int _reactorWorkingCache = 0;
double _reactorPowerMWCache = 0;
const double REACTOR_CACHE_REFRESH = 2.0;

//Можно трогать
const double ALIGN_EPS = 0.998;   // ~2.5°
const double min_GyroSpeed = 0.2;


const bool gravitationDanger = false;
//В скобках значения это R, G, B 
//SPACE COLORS(YOUR COLOR OR SYSTEM COLOR)

Color _colorDangerSpace = new Color(255, 100, 0);
Color _colorSafeSpace = new Color(0, 95, 255);

//Color _colorDangerSpace = Color.Orange;
//Color _colorSafeSpace = Color.Blue;

//GRAVITY COLORS(YOUR COLOR OR SYSTEM COLOR)
Color _colorDangerGravity = Color.Red;
Color _colorSafeGravity = Color.Green;

//Color _colorDangerGravity = new Color(255, 105, 180); // розовый (hot pink)
//Color _colorSafeGravity = new Color(180, 255, 0);     // ярко-лаймовый

//Sizes LCD
float _debugSize = 0.63f;
float _gravitySize = 0.73f;
float _spaceSize = 0.8f;

IMyTextPanel _followTP;
string followTPName = "Self(FS)";


//ДАЛЬШЕ ЛУЧШЕ НЕ ТРОГАТЬ
string separator = "====================================";
string thinSep   = "------------------------------------";

//GRAVITY AUTOBRAKE STRENGHT
const double maxSpeed = 2.0;
double errorPforLCD;

//Self Speed
Vector3D _targetVelocityVec = Vector3D.Zero;
bool _shouldMatchSpeed = false;
bool _wasInCruise = false;
const double MAX_CRUISE_SPEED = 100.0;

//GPS
IMyRemoteControl _rc;
Vector3D _targetGPS = Vector3D.Zero;
bool _hasTarget = false;
string rcCustomName = "Дистанционное управление";


//space brake
double _needUp = 0;
double _needDown = 0;
double _needLeft = 0;
double _needRight = 0;

string bestSide = "";

string msgspace = "";



Vector3D _planetCenter = Vector3D.Zero;   // Центр планеты
Vector3D _surfacePoint = Vector3D.Zero;   // Точка на поверхности
double _planetRadius = 0;                 // Радиус планеты
bool _planetDataReady = false;            // Флаг: данные собраны
double _smoothedSeaLevelHeight = 0;


double _cachedMinSafeH = -1;
double _cachedMinSafeHTimer = 0;
const double MIN_SAFE_H_REFRESH = 2.0;  // раз в 2 секунды








//Dodge Math
double _tDodge = 0;
double _tImpact = 0;
bool _canDodge = false;




//Dodge maneuver
int _dodgePhase = 0; // 0 = неактивен, 1 = выходим вбок, 2 = летим вдоль курса, 3 = возвращаемся
Vector3D _dodgeStartPos = Vector3D.Zero;
Vector3D _dodgeSideDir = Vector3D.Zero;
double _dodgeNeed = 0;
Vector3D _originalVelocity = Vector3D.Zero;

float dodgeYaw = 0;
float dodgePitch = 0;

double _dodgeTimer = 0.0;

//GPS Points
Dictionary<string, Vector3D> _gpsPoints = new Dictionary<string, Vector3D>();
string _currentTargetName = "";

//msg controller
double _msgTimer = 0;
const double MSG_CLEAR = 10.0;

//TWR
double TWR;

bool _spaceMode = false;

double minAccel = -100.0;
double maxAccel = 100.0;

double _manualTime = 15.0;
int SMOOTH_FRAMES = 6; //Кол-во копий acceleration(Больше = медленнее реакция, но плавнее)
bool _uniAuto = true;  // false = MANUAL, true = UNIAUTO
double _safeLandingSpeed = 15.0;
bool safeLanding = false;

double zapasSD = 1000.0;


double _stopDistance = double.PositiveInfinity;
double _maxBrakeAccel = 0;
bool _cannotStop = false;


//xH pressets( Влияют на посадку, если агрессивный режим сирена при низких высотах орет много,
// 				стандарт орет Балансировано non agressive тише на низких высотах xc это базовый коефициент)
string _xhProfile = "s";

double _xa = 0.5;
double _xb = 0.75;
double _xc = 1.0;




// ============================================================
// UNI MULTIPLIER
// ============================================================
// const:1.0  = standard
// const:1.5  = +50% earlier
// const:0.7  = 30% later
double _uniMultiplier = 1.0; // 1.0 = стандарт;
double _sirenMinHeight = 400.0;
double _sirenCooldown = 0.0;

bool _autoBrake = true;
double _brakeDelayTimer = 0.0;
bool _autoOrient = false;
double _orientStableTimer = 0.0;
const double ORIENT_STABLE_TIME = 2.0;  
const double BRAKE_DELAY = 3.0;   // задержка тормоза (Чтобы не срабатывал с сиреной, ибо каждый раз будет врубаться и мешать)

bool _debugMode = false;
double _massX = 1.0;
double _speedFactor = 1.0;
double xH = 1.0;

string _error = null;

double _lastSpeed = 0;
string _message = null;


// Флаги для космо вывода
bool _showMass = true;
bool _showDampners = true;
bool _showFuel = false;
bool _showBattery = false; // только из группы Battery
bool _showReactors = false;

// Флаги для планетарного вывода
bool _showHeight = true;
bool _showDownSpeed = true;

bool _showAccel = true;
bool _showGravity = true;
bool _showMode = true;
bool _showImpactTime = true;
bool _showStatus = true;
bool _showImpactMode = true;
bool _showUniImpact = true;
bool _showX = true;
bool _showAutoBrake = true;
bool _showLandingH = true;

//флаг имени
bool _showName = true;



//Raycast for SPACE
long _ownGridId = 0;

double _raycastDistance = 3000; //Изменение значения ни на что не повлияет
double _raycastTimer = 0;
double _raycastInterval = 1.0; // 1 секунда по умолчанию

long _lastTargetId = 0;
Vector3D _lastTargetPosition = Vector3D.Zero;
double _lastTargetDistance = 0;

MyDetectedEntityInfo _lastDetectedInfo;
double _targetLostTimer = 0;
const double TARGET_LOST_SECONDS = 3.0; // 3 секунды
//AB S
Vector3D _sidePoint = Vector3D.Zero;
double safetyMargin = 120;

//For Radar WMI(Func:Ray for Space)
enum TargetRelation : byte
{
    Neutral = 0,      // НЕ 1
    Other = 0,        // НЕ 128
    Enemy = 1,        // НЕ 4
    Friendly = 2,     // Совпадает
    Locked = 4,       // Флаг захвата
    LargeGrid = 8,    // Совпадает
    SmallGrid = 16,   // Совпадает
    Missile = 32,     // НЕ 64
    Asteroid = 64,    // НЕ 32
    
    RelationMask = Neutral | Enemy | Friendly,
    TypeMask = LargeGrid | SmallGrid | Other | Missile | Asteroid
}


// Переменные для сирены
double _sirenTimer = 0.0;
bool _sirenState = false;
bool _lastDanger = false;

double _currentHeight = 0;
Vector3D _currentVelocity = Vector3D.Zero;
Vector3D _currentGravity = Vector3D.Zero;
double _timeToImpact = 0;
double _downSpeed = 0;
double _downAccel = 0;
double _smoothedAccel = 0;

Vector3D _lastVelocity = Vector3D.Zero;
int _frameCount = 0;
Queue<double> _accelHistory = new Queue<double>();

Queue<double> _brakeHistory = new Queue<double>();

// ============================================================
// ДЛЯ STOP DISTANCE
double _shipMass = 0;

public Program()
{
    Runtime.UpdateFrequency = UpdateFrequency.Update10;
    FindBlocks();
	LoadSettings();
	_thrustCalculator = new ThrustDirectionCalculator(Me.CubeGrid, _thrusters);
	_thrustByDirCacheTimer = THRUST_CACHE_REFRESH;
	Operation_Bar ThisBar = new Operation_Bar(this, "Falling STAR", "ALPHA_03");
}

void LoadSettings()
{
    if (!string.IsNullOrEmpty(Storage))
    {
        // Разделяем на базовые настройки и флаги
        string[] parts = Storage.Split('|');
        if (parts.Length >= 1)
        {
            string[] baseParts = parts[0].Split(';');
            if (baseParts.Length == 13)
            {
                double.TryParse(baseParts[0], out _sirenMinHeight);
                double.TryParse(baseParts[1], out _uniMultiplier);
                double.TryParse(baseParts[2], out _massX);
                bool.TryParse(baseParts[3], out _autoBrake);
                bool.TryParse(baseParts[4], out _uniAuto);
                bool.TryParse(baseParts[5], out _debugMode);
                double.TryParse(baseParts[6], out _manualTime);
                double.TryParse(baseParts[7], out _speedFactor);
				double.TryParse(baseParts[8], out safetyMargin);
				SetXHProfile(baseParts[9].Trim());
				float.TryParse(baseParts[10], out _debugSize);
                float.TryParse(baseParts[11], out _gravitySize);
                float.TryParse(baseParts[12], out _spaceSize);
				
            }
        }
        
        // Загружаем флаги, если они есть
        if (parts.Length >= 2)
        {
            string[] flags = parts[1].Split(',');
            if (flags.Length >= 18) // Количество флагов
            {
                bool.TryParse(flags[0], out _showMass);
                bool.TryParse(flags[1], out _showDampners);
                bool.TryParse(flags[2], out _showFuel);
                bool.TryParse(flags[3], out _showBattery);
                bool.TryParse(flags[4], out _showReactors);
                bool.TryParse(flags[5], out _showHeight);
                bool.TryParse(flags[6], out _showDownSpeed);
                bool.TryParse(flags[7], out _showAccel);
                bool.TryParse(flags[8], out _showGravity);
                bool.TryParse(flags[9], out _showMode);
                bool.TryParse(flags[10], out _showImpactTime);
                bool.TryParse(flags[11], out _showStatus);
                bool.TryParse(flags[12], out _showImpactMode);
                bool.TryParse(flags[13], out _showUniImpact);
                bool.TryParse(flags[14], out _showX);
                bool.TryParse(flags[15], out _showAutoBrake);
                bool.TryParse(flags[16], out _showLandingH);
                bool.TryParse(flags[17], out _showName);
            }
        }
    }
}

public void Main(string arg, UpdateType updateSource)
{
	Operation_Bar.DisplayBar();
	if ((updateSource & UpdateType.Update1) != 0) 
		SMOOTH_FRAMES = 6;
	else 
		SMOOTH_FRAMES = 2;
	if (!string.IsNullOrWhiteSpace(arg))
{
    string cmd = arg.ToLower().Trim();
	
	if (cmd == "debug")
	{
		_debugMode = !_debugMode;
		Echo($"Debug mode: {(_debugMode ? "ON" : "OFF")}");
		SetMessage($"debug: Changed");
		return;
	}
	//xH changer change profile of xH where:
	//a = h < 2000 && v < 100, b = h < 4500 && v < 150, c = standart number. v - Velocity, h - current Height
	if (cmd.StartsWith("xh:"))
	{
		string profile = cmd.Substring(3).Trim().ToLower();
		if (profile == "s" || profile == "na" || profile == "a")
		{
			SetXHProfile(profile);
			SetMessage($"XH: {profile.ToUpper()}");
			Echo($"XH profile: {profile.ToUpper()}");
		}
		else
		{
			SetError($"Unknown profile: {profile}. Use: s (standart), na (non agressive), a (agressive)");
			Echo(_error);
		}
		return;
	}
	//TWR
	else if (cmd.StartsWith("twr:"))
	{
		// Формат: twr:11.77:U
		string[] parts = cmd.Substring(4).Trim().Split(':');
    
		if (parts.Length == 2)
		{
			double g;
			string dir = parts[1].ToUpper();
        
			if (double.TryParse(parts[0], out g) && g > 0)
			{
				GetTWR(g, dir, true);
			}
			else
			{
				SetError($"Invalid gravity: '{parts[0]}'. Use number like 9.81");
			}
		}
		else
		{
			SetError("Usage: twr:GRAVITY:DIR (e.g. twr:11.77:U)");
			Echo("DIR: U(up), D(down), L(left), R(right), F(forward), B(backward)");
		}
		return;
	}
	
	//size
	if (cmd == "size")
	{
		SetMessage($"Sizes: g={_gravitySize:F2}, s={_spaceSize:F2}");
		return;
	}
	if (cmd.StartsWith("size:"))
	{
		string val = cmd.Substring(5).Trim();
		string[] parts = val.Split(':');
		float sz;
		if (parts.Length == 2 && float.TryParse(parts[1], out sz) && sz > 0)
		{
			string target = parts[0].ToLower();
			if (target == "g") _gravitySize = sz;
			else if (target == "s") _spaceSize = sz;
			else { SetError($"Unknown target: {target}. Use \"g\" or \"s\""); return; }
			SaveSettings();
			SetMessage($"Size {target}: {sz:F2}");
		}
		else
		{
			SetError("Usage: size:g:0.8 | size:s:0.9");
		}
		return;
	}
	//GPS Saver
	else if (cmd == "save")
	{
		SavePoint("SavedPoint");
	}
	else if (cmd == "goto")
	{
		GoToPosition();
	}
	else if (cmd == "stop")
    {
        StopAutopilot();
    }
    else if (cmd == "del")
    {
        DeleteWaypoints();
    }
    else if (cmd == "gps")
    {
        ShowAutopilotStatus();
    }

	//its simple autobrake on your dampners "Z"
	if (cmd == "autobrake")
	{
		_autoBrake = !_autoBrake;
		SaveSettings();
		Echo($"Auto brake: {(_autoBrake ? "ON" : "OFF")}");
		SetMessage($"Auto brake: Changed");
		return;
	}
	// CA - применить настройки (mult:massx:speedfactor:landing)
	double mult, massx, speedfactor, landing;
	if (cmd.StartsWith("ca:"))
	{
		string args = cmd.Substring(3).Trim();
		string[] parts = args.Split(':');

		if (parts.Length == 4 &&
			double.TryParse(parts[0], out mult) &&
			double.TryParse(parts[1], out massx) &&
			double.TryParse(parts[2], out speedfactor) &&
			double.TryParse(parts[3], out landing))
		{
			_uniMultiplier = Math.Max(0.1, mult);
			_massX = Math.Max(0.1, massx);
			_speedFactor = Math.Max(0.1, speedfactor);
			_sirenMinHeight = Math.Max(0, landing);
			SaveSettings();
			Echo($"Applied: mult:{_uniMultiplier:F2}, massx:{_massX:F2}, speedfactor:{_speedFactor:F2}, landing:{_sirenMinHeight:F0}");
			SetMessage("CA: OK");
		}
		else
		{
			SetError("CA: Need 4 numbers: ca:mult:massx:speedfactor:landing");
			Echo(_error);
		}
		return;
	}
	//Landing ccchanger(Height Where is danger not work)
	if (cmd.StartsWith("landing:"))
	{
		string val = cmd.Substring(8).Trim();
		double newHeight;
		if (double.TryParse(val, out newHeight) && newHeight >= 0)
		{
			_sirenMinHeight = newHeight;
			SaveSettings();
			Echo($"LANDING HEIGHT: {_sirenMinHeight:F0} m");
		SetMessage($"Land h: {_sirenMinHeight:F0} [[OK]]");
		}
		else
		{
			SetError("Invalid height value. Use positive number.");
		}
		return;
	}
    if (cmd == "mode")
	{
		_uniAuto = !_uniAuto;
		SaveSettings();
		Echo($"Impact mode: {(_uniAuto ? "UNIAUTO" : "MANUAL")}");
		SetMessage($"Impact mode: Changed");
		return;
	}
	//ManualTime Changer
	if (cmd.StartsWith("mt:"))
	{
		string val = cmd.Substring(3).Trim();
		double newTime;
		if (double.TryParse(val, out newTime) && newTime > 0)
		{
			_manualTime = newTime;
			SaveSettings();
			Echo($"MANUAL TIME: {_manualTime:F1} s");
			SetMessage($"Manual time: {_manualTime:F1}s");
		}
		else
		{
			SetError($"Invalid time '{val}'. Use positive number.");
		}
		return;
	}
	if (cmd.StartsWith("sds:"))
	{
		string val = cmd.Substring(4).Trim();
		if (double.TryParse(val, out safetyMargin) && safetyMargin > 0)
		{
			Echo($"SafetyDistanceSpace: {safetyMargin} m");
			SetMessage($"SafetyDistanceSpace: {safetyMargin} m(DEF:120)");
		}
		else
		{
			SetError($"Invalid num '{val}'. Use positive number.");
		}
		return;
	}
    if (cmd == "refresh")
    {
        FindBlocks();
		_batteryInfoCache = "";              // ← сброс
		_batteryInfoCacheTimer = 0;
		_reactorInfoCacheTimer = 0;
		_thrustByDirCacheTimer = THRUST_CACHE_REFRESH;
        Echo("Blocks refreshed");
		SetMessage($"Blocks refreshed");
        return;
    }
	if (cmd == "reset")
	{
		// Основные настройки
		_sirenMinHeight = 400.0; _uniMultiplier = 1.0; _massX = 1.0;
		_autoBrake = true; _uniAuto = true; _debugMode = false;
		_manualTime = 15.0; _speedFactor = 1.0; safetyMargin = 120;
		_debugSize = 0.63f; _gravitySize = 0.73f; _spaceSize = 0.8f;
		SetXHProfile("s");

		// Флаги
		_showMass = true; _showDampners = true; _showFuel = false;
		_showBattery = false; _showReactors = false;
		_showHeight = true; _showDownSpeed = true;
		_showAccel = true; _showGravity = true; _showMode = true;
		_showImpactTime = true; _showStatus = true; _showImpactMode = true;
		_showUniImpact = true; _showX = true; _showAutoBrake = true;
		_showLandingH = true; _showName = true;

		SaveSettings();
		SetMessage("Settings reset");
		Echo("=== RESET OK ===");
		return;
	}
	//Help Message
	if (cmd == "help" || cmd == "?")
	{
		SetMessage("| autobrake | mode | refresh | reset |! mult:1.2 | massx:1.5 | speedfactor:0.9 | landing:400 !| = |! ca:1.2:1.5:0.9:400 !| f:name | mt:15 | xh:s|na|a |");
		Echo(_message);
		return;
	}
	if (cmd == "show")
	{
		SetMessage(
			$"[H:{_sirenMinHeight:F0} | MULT:{_uniMultiplier:F2} | MX:{_massX:F2} | ]" +
			$"SF:{_speedFactor:F2} | SDS:{safetyMargin:F0} | XH:{_xhProfile.ToUpper()} | " +
			$"AB:{(_autoBrake?"ON":"OFF")} | MODE:{(_uniAuto?"UNI":"MAN")} | MT:{_manualTime:F1}\n" +
			$"G Size:  {_gravitySize:F2}\n" +
			$"S Size:  {_spaceSize:F2}"
		);
		return;
	}
	//Speed Factor Changer
	if (cmd.StartsWith("speedfactor:"))
	{
		string val = cmd.Substring(12).Trim();
		double newFactor;
		if (double.TryParse(val, out newFactor) && newFactor > 0)
		{
			_speedFactor = newFactor;
			SaveSettings();
			Echo($"SPEED FACTOR: {_speedFactor:F2}");
			SetMessage($"Speed factor: {_speedFactor:F2}");
		}
		else
		{
			SetError($"Invalid speed factor '{val}'. Use positive number.");
		}
		return;
	}
	//MassX Changer
	if (cmd.StartsWith("massx:"))
	{
		string val = cmd.Substring(6).Trim();
		double newMassX;
		if (double.TryParse(val, out newMassX) && newMassX >= 0)
		{
			_massX = newMassX;
			SaveSettings();
			Echo($"MASS X: {_massX:F2}");
			SetMessage($"mass x:Changed");
		}
		else
		{
			SetError($"Invalid massX value '{val}'. Use positive number.");
		}
		return;
	}
	// STFU - заткнуть сирену на (n) секунд
	if (cmd == "stfu" || cmd == "silence")
	{
		StopSiren();
		_sirenCooldown = 20.0; // 20 секунд тишины
		_lastDanger = false;
		SetMessage("Siren silenced for 15s");
		Echo("Siren silenced for 15 seconds");
		return;
	}
	//Self Command
	else if (cmd == "self")
	{
		if (_controller == null)
		{
			SetMessage("[-] Контроллер не найден");
			return;
		}

		Vector3D vel = _controller.GetShipVelocities().LinearVelocity;
		double spd = vel.Length();

		if (spd > MAX_CRUISE_SPEED)
		{
			_targetVelocityVec = Vector3D.Normalize(vel) * MAX_CRUISE_SPEED;
			SetMessage($"[>] Self Speed clamped: {spd:F1} → {MAX_CRUISE_SPEED:F0} м/с");
		}
		else
		{
			_targetVelocityVec = vel;
			SetMessage($"[>] Self Speed: {spd:F1} м/с");
		}

		_shouldMatchSpeed = true;
		_controller.DampenersOverride = true;
		_wasInCruise = true;
	}
	else if (cmd == "clearself")
	{
		ClearSelfSpeed();
		_wasInCruise = false;
	}
	
    if (cmd.StartsWith("mult:"))
	{
		string val = cmd.Substring(5).Trim();
		double newMult;
		if (double.TryParse(val, out newMult) && newMult > 0)
		{
			_uniMultiplier = newMult;
			SaveSettings();
			Echo($"UNI MULT: {_uniMultiplier:F2}x");
			SetMessage($"UNI MULT: Changed");
		}
		else
		{
			SetError($"Invalid multiplier '{val}'. Use positive number.");
		}
		return;
	}
	if (cmd.StartsWith("f:"))
	{
		string param = cmd.Substring(2).Trim();
		string status = "";
    
		if (param == "mass") { _showMass = !_showMass; status = $"Mass: {(_showMass ? "ON" : "OFF")}"; }
		else if (param == "dampners") { _showDampners = !_showDampners; status = $"Dampners: {(_showDampners ? "ON" : "OFF")}"; }
		else if (param == "fuel") { _showFuel = !_showFuel; status = $"Fuel: {(_showFuel ? "ON" : "OFF")}"; }
		else if (param == "battery") { _showBattery = !_showBattery; status = $"Battery: {(_showBattery ? "ON" : "OFF")}"; }
		else if (param == "reactors") { _showReactors = !_showReactors; status = $"Reactors: {(_showReactors ? "ON" : "OFF")}"; }
		else if (param == "height") { _showHeight = !_showHeight; status = $"Height: {(_showHeight ? "ON" : "OFF")}"; }
		else if (param == "speed") { _showDownSpeed = !_showDownSpeed; status = $"Speed: {(_showDownSpeed ? "ON" : "OFF")}"; }
		else if (param == "accel") { _showAccel = !_showAccel; status = $"Accel: {(_showAccel ? "ON" : "OFF")}"; }
		else if (param == "gravity") { _showGravity = !_showGravity; status = $"Gravity: {(_showGravity ? "ON" : "OFF")}"; }
		else if (param == "mode") { _showMode = !_showMode; status = $"Mode: {(_showMode ? "ON" : "OFF")}"; }
		else if (param == "impacttime") { _showImpactTime = !_showImpactTime; status = $"Impact Time: {(_showImpactTime ? "ON" : "OFF")}"; }
		else if (param == "status") { _showStatus = !_showStatus; status = $"Status: {(_showStatus ? "ON" : "OFF")}"; }
		else if (param == "impactmode") { _showImpactMode = !_showImpactMode; status = $"Impact Mode: {(_showImpactMode ? "ON" : "OFF")}"; }
		else if (param == "uniimpact") { _showUniImpact = !_showUniImpact; status = $"Uni Impact: {(_showUniImpact ? "ON" : "OFF")}"; }
		else if (param == "mx") { _showX = !_showX; status = $"Uni Mult: {(_showX ? "ON" : "OFF")}"; }
		else if (param == "autobrake") { _showAutoBrake = !_showAutoBrake; status = $"Auto Brake: {(_showAutoBrake ? "ON" : "OFF")}"; }
		else if (param == "name") { _showName = !_showName; status = $"Name: {(_showName ? "ON" : "OFF")}"; }
		else if (param == "landing") { _showLandingH = !_showLandingH; status = $"Landing H: {(_showLandingH ? "ON" : "OFF")}"; }
		else { SetMessage($"Unknown parameter: {param}"); return; }
		SaveSettings();
		SetMessage(status);
		return;
	}
}
	if (_controller == null)
    {	
		SetError("No ship controller found");
        return;
    }
	    // ===== АВТОМАТИЧЕСКОЕ ОБНОВЛЕНИЕ =====
    UpdateAutopilot();
	UpdateMessages();
	SpeedMatcher();
	UpdateFollowingTP();

    // ============================================================
    // 1. СБОР ДАННЫХ

    _currentGravity = _controller.GetNaturalGravity();
    double grav = _currentGravity.Length();

    // Собираем двигатели и массу
    _shipMass = _controller.CalculateShipMass().PhysicalMass;
    _currentVelocity = _controller.GetShipVelocities().LinearVelocity;

    // Если есть гравитация - считаем время до столкновения
	_prevSpaceMode = _spaceMode;
	_spaceMode = grav < 0.1;
	
    if (grav >= 0.1)
    {
		//_spaceMode = false;
		if (_prevSpaceMode)   // ← только что вошёл в гравитацию
		{
			_frameCount = 0;
			_accelHistory.Clear();
		}
		if (!_planetDataReady && _lastTargetId == 0)
			CapturePlanetData(grav);
		else
			RaycastForward();
		CalculateNeedByHit();
		bestSide = SelectBestDodgeSide();
		
		
		if (!_controller.TryGetPlanetElevation(MyPlanetElevation.Surface, out _currentHeight))
		{
			SetError("ERROR: No planet elevation");
			if (_lcd != null) _lcd.WriteText("ERROR: No planet elevation");
			StopSiren();
			return;
		}
		double seaLevelHeight;
		if (!_controller.TryGetPlanetElevation(MyPlanetElevation.Sealevel, out seaLevelHeight))
		{
			seaLevelHeight = _currentHeight;  // fallback, если вдруг не получилось
		}
		if (GravHeightForScript == 0 && _planetDataReady)
			GravHeightForScript = CalculateGravityFieldHeight();


		// ===== DODGE ОТ АСТЕРОИДА (без планетарной логики) =====
		bool objDodge = CheckObjectDodge();
		RunObjectDodge(objDodge);
		
		
		
		
		
		// ... расчёт _downSpeed, _smoothedAccel, _timeToImpact, danger ...
        Vector3D downDir = Vector3D.Normalize(_currentGravity);

        _downSpeed = Vector3D.Dot(_currentVelocity, downDir);
        if (_downSpeed < 0) _downSpeed = 0;
		safeLanding = _downSpeed <= _safeLandingSpeed && _currentHeight > 30;

        _frameCount++;

        if (_frameCount == 1)
        {
            _lastVelocity = _currentVelocity;
            _downAccel = 0;
            _smoothedAccel = 0;
            _accelHistory.Clear();
        }
        else
        {
            double currentDownSpeed = Vector3D.Dot(_currentVelocity, downDir);
            double lastDownSpeed = Vector3D.Dot(_lastVelocity, downDir);
			
			double deltaTime = (double)Runtime.TimeSinceLastRun.TotalSeconds;     
            if (deltaTime < 0.001) deltaTime = 0.001;
			double rawAccel = (currentDownSpeed - lastDownSpeed) / deltaTime;
            
            if (rawAccel > maxAccel) rawAccel = maxAccel;
			if (rawAccel < minAccel) rawAccel = minAccel;
            
            _downAccel = rawAccel;
            
            _accelHistory.Enqueue(rawAccel);
            if (_accelHistory.Count > SMOOTH_FRAMES)
                _accelHistory.Dequeue();
            
            double sum = 0;
            foreach (double val in _accelHistory)
                sum += val;
            _smoothedAccel = sum / _accelHistory.Count;
            
            _lastVelocity = _currentVelocity;
        }
		
        double h = _currentHeight;
        double v = _downSpeed;
        double g = grav;
        double a = _smoothedAccel;

        string mode = "";
        double timeToImpact = 0;
		double uniImpact = CalculateUniversalImpactTime();

        if (v <= 0.01)
        {
            timeToImpact = double.PositiveInfinity;
            mode = "NO DOWN SPEED";
        }
        else if (Math.Abs(a) < 0.5)
        {
            timeToImpact = h / v;
            mode = "FIXED SPEED";
        }
        else if (Math.Abs(a - g) < 0.5)  // a примерно равно g СВОБОДНОЕ ПАДЕНИЕ
        {
            double discriminant = v * v + 2 * g * h;
            if (discriminant < 0)
            {
                timeToImpact = double.PositiveInfinity;
            }
            else
            {
                timeToImpact = (Math.Sqrt(discriminant) - v) / g;
                if (timeToImpact < 0) timeToImpact = double.PositiveInfinity;
            }
            mode = "FREE FALL";
        }
        else if (a < -0.5)
        {
            //timeToImpact = h / v; Old Variant
            //mode = "BRAKING";
			double discriminant = v * v + 2 * a * h;
			if (discriminant < 0)
			{
				// останавливаемся до земли — импакта не будет
				timeToImpact = double.PositiveInfinity;
			}
			else
			{
				// два корня, берём меньший положительный
				double sqrtD = Math.Sqrt(discriminant);
				double t1 = (-v + sqrtD) / a;
				double t2 = (-v - sqrtD) / a;
				
				// при a < 0 оба могут быть положительными — берём меньший
				double t;
				if (t1 > 0 && t2 > 0)
					t = Math.Min(t1, t2);
				else if (t1 > 0)
					t = t1;
				else if (t2 > 0)
					t = t2;
				else
					t = double.PositiveInfinity;
				
				timeToImpact = t;
			}
			mode = "BRAKING";
        }
        else
        {
            double discriminant = v * v + 2 * a * h;
            if (discriminant < 0)
            {
                timeToImpact = double.PositiveInfinity;
            }
            else
            {
                timeToImpact = (Math.Sqrt(discriminant) - v) / a;
                if (timeToImpact < 0) timeToImpact = double.PositiveInfinity;
            }
            mode = "CHANGING";
        }

        _timeToImpact = timeToImpact;
		bool danger;
		if (_uniAuto)
		{
			danger = _timeToImpact < uniImpact && !double.IsInfinity(_timeToImpact);
		}
		else
		{
			danger = _timeToImpact < _manualTime && !double.IsInfinity(_timeToImpact);
		}
		string crashStatus = GetCrashStatus();
		bool sirenTrigger = crashStatus.Contains("(Red)") || crashStatus.Contains("(Orange)");
		bool graviTrigger = crashStatus.Contains("(Blue)");
		
		
		bool sirenDanger = danger && !safeLanding;
		bool sirenCrash = sirenTrigger && !safeLanding;
		
		
        UpdateSiren(sirenDanger || sirenCrash || graviTrigger);
		// ============================================================
        // АВТОТОРМОЖЕНИЕ

        if (_autoBrake && _controller != null && _currentHeight > _sirenMinHeight)
		{
			if (danger || sirenTrigger || graviTrigger)
			{
				// Сброс доджа: если мы уже в зоне опасности по высоте,
				// приоритет — торможение перед землёй, а не уклонение от астероида.
				// (Додж от астероида актуален только на высоте > _sirenMinHeight.)
				_dodgePhase = 0;      // ← сброс
				_dodgeTimer = 0.0;
				
				if (_shouldMatchSpeed && !_wasInCruise)
					_wasInCruise = true;
				
				bool doingZeroDelay = false;
				if (InvertedShip() || _wasInCruise)
					doingZeroDelay = true;
					
				
				double effectiveDelay = doingZeroDelay ? 0.0 : BRAKE_DELAY;
				 
				
				_brakeDelayTimer += Runtime.TimeSinceLastRun.TotalSeconds;
				
				if (_brakeDelayTimer >= effectiveDelay)
				{
					if (_wasInCruise && !danger)
					{
						_controller.DampenersOverride = true;
						_autoOrient = true;
						_orientStableTimer = 0.0;
						AutoOrientToGravity();
					}
					else
					{
						ClearSelfSpeed();
						_wasInCruise = false;
						_controller.DampenersOverride = true;
						_autoOrient = true;
						AutoOrientToGravity();
					}
				}
			}
			else if (_autoOrient)
			{
				// Опасность миновала, но ориентация ещё не завершена.
				// Продолжаем крутить, пока currentDot не станет > 0.999.
				if (IsOrientationComplete())        // ← вот тут проверяем ПЕРЕД выключением
				{
					_orientStableTimer += Runtime.TimeSinceLastRun.TotalSeconds;
					if (_orientStableTimer >= ORIENT_STABLE_TIME)
					{
						_autoOrient = false;  
						ReleaseGyros();
						_brakeDelayTimer = 0.0;
						_orientStableTimer = 0.0;
					}
				}
				else
					_orientStableTimer = 0.0;
				if (_autoOrient)
					AutoOrientToGravity();
			}
			else
			{
				// Всё спокойно и ориентация завершена — отпускаем гироскопы.
				_brakeDelayTimer = 0.0;
				//ReleaseGyros();
			}
		}
		else
		{
			_brakeDelayTimer = 0.0;
			_orientStableTimer = 0.0;
			_autoOrient = false;
			ReleaseGyros();
		}
		

        string timeStr = double.IsInfinity(_timeToImpact) ? "INF" : _timeToImpact.ToString("F1");
        string statusStr = danger ? "DANGER! PULL UP!" : "SAFE";
		if (danger == false)
			statusStr = GetCrashStatus();
		string modeName = _uniAuto ? "UNI" : "MAN";
		double terrainHeight = seaLevelHeight - _currentHeight;
		double MSH = GetMinSafeHeightCached();
		double ConvertedMsh = (!_planetDataReady || MSH < 0) ? double.NaN : MSH - terrainHeight;
		if (ConvertedMsh < 0)
			ConvertedMsh = 0;

			
		string altLine = "";
		if (_showHeight || _showLandingH)
		{
			List<string> altParts = new List<string>();
			if (_showHeight)
			{
				string minStr = double.IsNaN(ConvertedMsh) ? "???" : $"{ConvertedMsh:F0}";
				altParts.Add($"ALT:{_currentHeight:F0}m");
				altParts.Add($"MIN:{minStr}m");
			}
			if (_showLandingH)
			{
				altParts.Add($"LND:{_sirenMinHeight:F0}m");
			}
			altLine = string.Join(" | ", altParts) + "\n";
		}

		// Формируем строку времени до столкновения
		string impactLine = "";
		if (_showImpactTime)
		{
			string secondPart = _uniAuto 
				? (_showUniImpact ? $" | UNI:{(double.IsInfinity(uniImpact) ? "INF" : uniImpact.ToString("F1") + "s")}" : "")
				: $" | MAN:{_manualTime:F1}s";
			impactLine = $"IMP TIME:  {timeStr}s{secondPart}\n";
		}
		string output = 
			(_showName ? "(Gravity) - Falling STAR\n" : "Planet: (Gravity) 0\n") +
			thinSep + "\n" +
			altLine +
			(_showGravity ? 
				$"Gravity:   {grav:F2} m/s²" + 
				(Math.Abs(grav - PredictGravity(0)) > 0.01 ? $" (Max:{PredictGravity(0):F2})" : "") + "\n" : "") +
			(_showDownSpeed ? $"Down-Vel:  {_downSpeed:F1} m/s\n" : "") +
			(_showAccel ? $"Accel:     {_smoothedAccel:F2} m/s²\n" : "") +
			thinSep + "\n" +
			(_showMode ? $"Mode:      {mode}\n" : "") +
			(_showStatus ? $"Status:    {statusStr}\n" : "") +
			(_showAutoBrake ? $"AutoBrake: {(_autoBrake ? "ON" : "OFF")}\n" : "") +
			impactLine +
			(_showImpactMode ? $"Imp Mode:  {modeName}\n" : "") +
			(_showX ? $"Mult:      {_uniMultiplier:F2}x | MassX:{_massX}x\n" : "") +
			separator;
			
		string outputD = 
			"=========================================\n" +
			$"Altimetry:      {_currentHeight:F0} : {ConvertedMsh:F0} m\n" +
			$"DOWN SPEED:  {_downSpeed:F1} m/s\n" +
			$"RAW ACCEL:   {_downAccel:F2} m/s²\n" +
			$"SMOOTH ACCEL:{_smoothedAccel:F2} m/s²\n" +
			$"FRAME:       {_frameCount}\n" +
			$"MODE:        {mode}\n" +
			$"IMPACT TIME: {timeStr} s\n" +
			$"STATUS:      {statusStr}\n" +
			$"IMPACT MODE: {modeName}\n" +
			$"Min Safe H: {GetMinSafeHeightCached():F0} | " +
			// ← ТОЛЬКО ОДНА СТРОКА! (в зависимости от режима)
			(_uniAuto ? 
				$"UNI IMPACT:  {(double.IsInfinity(uniImpact) ? "INF" : uniImpact.ToString("F1"))} s\n" :
				$"MANUAL TIME: {_manualTime:F1} s\n") +
			$"UNI MULT:    {_uniMultiplier:F2}x | MASSX:{_massX}x\n" +
			$"AUTO BRAKE:  {(_autoBrake ? "ON" : "OFF")}\n" +
			(_showLandingH ? $"LANDING h↑:   {_sirenMinHeight:F0} m\n" : "") +
			$"Error Gyro:{errorPforLCD}\n" +
			$"Inv Ship:{InvertedShip()}\n" +
			"=========================================";
			
		//Вывод в Программный БЛОК gravity/Programmable Block Output gravity
		if (_debugMode)
		{
			Echo($"xH:A-{_xa}|B-{_xb}|C-{_xc}");
		}
		if (_message != null)
			Echo($"Message\n{_message}");

		if (_error != null)
			Echo($"Error\n{_error}");
		
		
        if (_lcd != null)
        {
            _lcd.ContentType = ContentType.TEXT_AND_IMAGE;
            _lcd.Font = "Monospace";
			_lcd.FontColor = _sirenState ? _colorDangerGravity : _colorSafeGravity;
			if (_debugMode == false)
			{
				_lcd.FontSize = _gravitySize;
				_lcd.WriteText(output);
			}
            else
			{
				_lcd.FontSize = _debugSize;
				_lcd.WriteText(outputD);
			}
        }
    }
    else
	{
    // КОСМОС
		if (GravHeightForScript != 0)
			GravHeightForScript = 0;
		Vector3D worldVelocity = _controller.GetShipVelocities().LinearVelocity;
		Vector3D thrustSumVector = _thrustCalculator.GetThrustInDirection(worldVelocity);
		
		Vector3D localVelocity = Vector3D.TransformNormal(worldVelocity, MatrixD.Transpose(_controller.WorldMatrix));
		Vector3D localThrust = Vector3D.Rotate(thrustSumVector, MatrixD.Transpose(_controller.WorldMatrix));
		
		
		Vector3D displacementVector = Vector3D.Zero;
		double maxTimeToStop = 0;
		for (int i = 0; i < 3; ++i)
		{
			double thrustSum = localThrust.GetDim(i);
			Vector3D direction = _baseDirection[i] * Math.Sign(thrustSum);
			thrustSum = Math.Abs(thrustSum);

			double acceleration = thrustSum / _shipMass;
			double relevantSpeed = Math.Abs(localVelocity.GetDim(i));
			double timeToStop = acceleration == 0 ? 0 : relevantSpeed / acceleration;
			double distToStop = relevantSpeed * timeToStop - 0.5 * acceleration * timeToStop * timeToStop;

			if (timeToStop > maxTimeToStop) maxTimeToStop = timeToStop;
			displacementVector += direction * distToStop;
		}

		double stopDist = displacementVector.Length();
		double stopTime = maxTimeToStop;
		
		
		if (!_prevSpaceMode)   // ← только что вышел в космос
		{
			_brakeHistory.Clear();
			_lastSpeed = _currentVelocity.Length();
		}
		RaycastForward();
		_planetDataReady = false;
		
		
		
		
		
		_smoothedSeaLevelHeight = 0;
		_autoOrient = false;
		
		_cachedMinSafeH = -1;  // ← сброс кэша
		if (IsDodgeableType(_lastDetectedInfo.Type))
		{
			CalculateNeedByHit();
			bestSide = SelectBestDodgeSide();
		}
		else
		{
			_needUp = _needDown = _needLeft = _needRight = 0;
			bestSide = "";
		}
		
		double speed = _currentVelocity.Length();
		
		// Проверка: успеваем ли
		if (bestSide != "")
		{
			double _speed = _currentVelocity.Length();
			_tImpact = _lastTargetDistance / Math.Max(0.1, _speed);

			var thrusts = GetThrustByDirection();
			double F = thrusts[bestSide];
			double need = (bestSide == "Up") ? _needUp :
						  (bestSide == "Down") ? _needDown :
						  (bestSide == "Left") ? _needLeft : _needRight;
			_tDodge = Math.Sqrt(2.0 * need / (F / Math.Max(1, _shipMass)));

			_canDodge = IsDodgeableType(_lastDetectedInfo.Type) && (_tDodge < _tImpact);
			if (_shouldMatchSpeed)
			{
				string tName = _lastDetectedInfo.IsEmpty() ? "?" : _lastDetectedInfo.Type.ToString();
				//msgspace = $"BEST:{bestSide} need:{need:F0} tDodge:{_tDodge:F1} tImpact:{_tImpact:F1} canDodge:{_canDodge} type:{tName}";
			}
		}
		
	
		//cosmo
		double deltaTime = (double)Runtime.TimeSinceLastRun.TotalSeconds;
		if (deltaTime < 0.001) deltaTime = 0.001;

		double rawAccel = (speed - _lastSpeed) / deltaTime;
		_lastSpeed = speed;
    
		if (rawAccel > maxAccel) rawAccel = maxAccel;
		if (rawAccel < minAccel) rawAccel = minAccel;
		
		_brakeHistory.Enqueue(rawAccel);
	if (_brakeHistory.Count > (SMOOTH_FRAMES))
		_brakeHistory.Dequeue();

	double sum = 0;
	foreach (double val in _brakeHistory)
		sum += val;
	double smoothedBrakeAccel = _brakeHistory.Count > 0 ? sum / _brakeHistory.Count : 0;

	double brakeAccel = smoothedBrakeAccel;
	if (Math.Abs(brakeAccel) < 0.40)
		brakeAccel = 0.00;
    
		Vector3D moveDir = Vector3D.Normalize(_currentVelocity);
		double totalThrust = 0;
		foreach (var t in _thrusters)
		{
			if (!t.IsWorking) continue;
			Vector3D thrustDir = -ThrustDir(t);
			double dot = Vector3D.Dot(thrustDir, moveDir);
			if (dot < 0) totalThrust += t.MaxEffectiveThrust * Math.Abs(dot);
		}
    
		double accel = totalThrust / Math.Max(1, _shipMass);
    
    
		
		double reactionTime = 2.0;
		double reactionDistance = speed * reactionTime;
		double totalStopDistance = reactionDistance + stopDist;
		
		
		if (!IsDodgeableType(_lastDetectedInfo.Type) && _dodgePhase > 0)
		{
			_dodgePhase = 0;
			_dodgeTimer = 0.0;
		}
		
		bool validDodgeTarget = IsDodgeableType(_lastDetectedInfo.Type);

		bool dodgeDanger = validDodgeTarget 
						   && !_canDodge 
						   && _tImpact < 2.0 
						   && _tImpact != 0.0;

		bool distanceDanger = validDodgeTarget 
                      && _lastTargetId != 0 
                      && !double.IsInfinity(totalStopDistance) 
                      && _lastTargetDistance < (totalStopDistance + safetyMargin);
					  
					  
		double currentSideOffset = Math.Abs(Vector3D.Dot(
			_controller.GetPosition() - _dodgeStartPos, 
			_dodgeSideDir));
		bool notEvadedYet = _dodgeNeed > 0 && currentSideOffset < _dodgeNeed;
		bool inDangerZone = distanceDanger || notEvadedYet;


		bool isCruise = _shouldMatchSpeed || (_dodgePhase > 0); 

		if (dodgeDanger || inDangerZone)
		{	
			UpdateSiren(true);
			if (_autoBrake == true && isCruise)
			{
				if (_dodgePhase == 0) ClearSelfSpeed();
				if (validDodgeTarget) 
					DodgeSideways();               // доджим ТОЛЬКО валидные цели
				else
					_controller.DampenersOverride = true; // планету/хрень просто тормозим
			}
			else if (_autoBrake == true && !isCruise)
				_controller.DampenersOverride = true;
		}
		else
		{
			if (_autoBrake == true && isCruise)
				if (_dodgePhase > 0) 
				{
					if (bestSide == "")
					{
						_dodgePhase = 0;
						_dodgeTimer = 0.0;
					}
					else
					{
						DodgeSideways(); // Доигрываем манёвр до конца, даже если астероид уже не опасен (нам нужно вернуться на курс)
					}
                }
				else
                {
                    // Если мы просто пролетели мимо, ничего не делаем (управление уже у игрока)
                }
				
			UpdateSiren(false);
		}

    // ВЫВОД В Программный БЛОК
    
		Echo(msgspace);
		if (_message != null)
			Echo($"Message\n{_message}");
		if (_error != null)
			Echo($"Error\n{_error}");
		

    // ВЫВОД НА LCD (из функции CalculateStopDistance)
    
		if (_lcd != null)
		{
			_lcd.ContentType = ContentType.TEXT_AND_IMAGE;
			_lcd.FontSize = _spaceSize;
			_lcd.Font = "Monospace";
			_lcd.FontColor = _sirenState ? _colorDangerSpace : _colorSafeSpace;
			_lcd.WriteText(CalculateStopDistance(brakeAccel, speed, accel, stopDist, stopTime));
		}
    
		}
}

// ОТДЕЛЬНЫЙ МЕТОД ДЛЯ SPACE
string CalculateStopDistance(double brakeAccel, double speed, double acceleration, double stopDist, double stopTime)
{
    string flightMode = _controller.DampenersOverride ? "ACTIVE" : "DRIFT";
    
    string batteryInfo = GetBatteryInfo();
    
    RefreshReactorInfo();
	int reactors = _reactorCountCache;
	int workingReactors = _reactorWorkingCache;
	double reactorPower = _reactorPowerMWCache;
    
    // Переменные для форматирования
    if (speed < 0.5)
    {
        return 
            "=========================================\n" +
			(_showName ? $"(Space) Falling STAR\n" : $"(SPACE)\n") +
            $"SPEED:         0.0 m/s\n" +
            $"STOP DIST:     0 m\n" +
            $"STOP TIME:     0.0 s\n" +
			$"ACCEL:         {brakeAccel:F2} m/s²\n" +
            (_showMass ? $"MASS:          {_shipMass/1000.0:F1} t\n" : "") +
            (_showDampners ? $"DAMPENERS:      {flightMode}\n" : "") +
			(_showAutoBrake ? $"AUTO BRAKE:    {(_autoBrake ? "ON" : "OFF")}\n" : "") +
            (_showFuel ? $"FUEL (H):      {GetFuelPercent():F0}%\n" : "") +
            (_showBattery ? $"BATTERY:       {batteryInfo}\n" : "") +
            (_showReactors ? $"REACTORS:      {workingReactors}/{reactors} ({reactorPower:F1}MW)\n" : "") +
            "=========================================";
    }
    
    
	
    
    
    return 
        "=========================================\n" +
        $"(Space) Falling STAR\n" +
        $"SPEED:         {speed:F1} m/s\n" +
        $"STOP DIST:     {stopDist:F0}\n" +
        $"STOP TIME:     {stopTime:F1} s\n" +
		$"ACCEL:         {brakeAccel:F2} m/s²\n" +
        (_showMass ? $"MASS:          {_shipMass/1000.0:F1} t\n" : "") +
        (_showDampners ? $"DAMPENERS:      {flightMode}\n" : "") +
		(_showAutoBrake ? $"AUTO BRAKE:    {(_autoBrake ? "ON" : "OFF")}\n" : "") +
        (_showFuel ? $"FUEL (H):      {GetFuelPercent():F0}%\n" : "") +
        (_showBattery ? $"BATTERY:       {batteryInfo}\n" : "") +
        (_showReactors ? $"REACTORS:      {workingReactors}/{reactors} ({reactorPower:F1}MW)\n" : "") +
		(_dodgePhase != 0 
        ? $"DODGE INFO: {_dodgePhase} | {(Vector3D.Dot(_controller.GetPosition() - _dodgeStartPos, _dodgeSideDir)):F0} m\n" +
          $"DODGE BEST: {(bestSide.Length > 0 ? bestSide[0].ToString() : "-")} | {_dodgeNeed:F0} m\n"
        : "") +
        "=========================================";
}

//SIREN

void UpdateSiren(bool danger)
{
	if (_sirenCooldown > 0)
    {
        _sirenCooldown -= Runtime.TimeSinceLastRun.TotalSeconds;
        if (_sirenCooldown < 0) _sirenCooldown = 0;
        StopSiren();
        _lastDanger = false;
        return;
    }
    // Проверка высоты ТОЛЬКО на планете (НЕ в космосе)
    if (!_spaceMode) // Если НЕ в космосе (на планете)
    {
        if (_currentHeight < _sirenMinHeight && _currentHeight > 0)
        {
            StopSiren();
            _lastDanger = false;
            return;
        }
    }
    // Если в космосе (_spaceMode == true) - пропускаем проверку высоты

    if (!danger)
    {
        StopSiren();
        _lastDanger = false;
        return;
    }

    if (!_lastDanger)
    {
        _sirenTimer = 0.0;
        _sirenState = true;
        if (_siren != null) _siren.Play();
        _lastDanger = true;
        return;
    }

    _sirenTimer += Runtime.TimeSinceLastRun.TotalSeconds;
    if (_sirenTimer >= 0.190)
    {
        _sirenTimer -= 0.190;
        _sirenState = !_sirenState;
        if (_siren != null)
        {
            if (_sirenState) _siren.Play();
            else _siren.Stop();
        }
    }
}

void StopSiren()
{
    _sirenTimer = 0.0;
    _sirenState = false;
    if (_siren != null) _siren.Stop();
}

// ПОИСК БЛОКОВ

void FindBlocks()
{
    // ===== КОНТРОЛЛЕР =====
    List<IMyShipController> controllers = new List<IMyShipController>();
    GridTerminalSystem.GetBlocksOfType(controllers, b => b.IsSameConstructAs(Me));
    _controller = controllers.Count > 0 ? controllers[0] : null;
    
    // ===== ДВИГАТЕЛИ =====
    _thrusters.Clear();
    GridTerminalSystem.GetBlocksOfType<IMyThrust>(
        _thrusters,
        t => t.IsSameConstructAs(Me)
    );
	if (_thrustCalculator != null)
		_thrustCalculator.ThrusterList = _thrusters;
	_ionThrusters = 0;
	_atmoThrusters = 0;
	_hydroThrusters = 0;

	foreach (var t in _thrusters)
	{
		if (!t.IsWorking) continue;
		string sub = t.BlockDefinition.SubtypeName;
		
		if (sub.Contains("Ion")) _ionThrusters++;
		else if (sub.Contains("Atmospheric")) _atmoThrusters++;
		else if (sub.Contains("Hydrogen")) _hydroThrusters++;
	}
	//Камеры
	IMyBlockGroup camGroup =
        GridTerminalSystem.GetBlockGroupWithName("CAM(FS)");
	if (camGroup != null)
    {
		_fsCameras.Clear();  
        camGroup.GetBlocksOfType<IMyCameraBlock>(_fsCameras);

        foreach (var cam in _fsCameras)
        {
            cam.EnableRaycast = true;
        }

        Echo("CAM(FS) found: " + _fsCameras.Count);
    }
    else
    {
		_fsCameras.Clear();
        SetError("Group 'CAM(FS)' not found!");
    }
	// ===== ГИРОСКОПЫ =====
	_gyros.Clear();
	GridTerminalSystem.GetBlocksOfType<IMyGyro>(
		_gyros,
		g => g.IsSameConstructAs(Me) && g.IsWorking
	);

    // ===== СИРЕНА =====
    List<IMySoundBlock> sounds = new List<IMySoundBlock>();
    GridTerminalSystem.GetBlocksOfType(sounds, b => b.IsSameConstructAs(Me) && b.CustomName.Contains("SIREN"));
    _siren = sounds.Count > 0 ? sounds[0] : null;

    // ===== LCD =====
    List<IMyTextPanel> panels = new List<IMyTextPanel>();
    GridTerminalSystem.GetBlocksOfType(panels, b => b.IsSameConstructAs(Me) && b.CustomName.Contains("FallingStar"));
    _lcd = panels.Count > 0 ? panels[0] : null;
	
	// ===== FOLLOWING TP =====
	List<IMyTextPanel> followPanels = new List<IMyTextPanel>();

	GridTerminalSystem.GetBlocksOfType(
		followPanels,
		b => b.IsSameConstructAs(Me) &&
			 b.CustomName.Contains(followTPName)
	);

	_followTP = followPanels.Count > 0 ? followPanels[0] : null;

    // ===== REMOTE CONTROL только с именем "Remote Control" =====
    List<IMyRemoteControl> rcs = new List<IMyRemoteControl>();
	GridTerminalSystem.GetBlocksOfType(rcs, b => b.IsSameConstructAs(Me) && (b.CustomName.Contains("Remote Control") || b.CustomName.Contains(rcCustomName)));
	_rc = rcs.Count > 0 ? rcs[0] : null;
	if (_rc != null)
		_ownGridId = _rc.CubeGrid.EntityId;

    // ===== ПРОВЕРКИ ОШИБОК ===== 
    if (_rc == null)
        SetError(_error + "\nWARNING: No Remote Control found with name 'Remote Control'");
	if (_lcd == null && _rc != null)
        SetError(_error + "\nWARNING: No LCD with 'FallingStar' in name found");
	if (_siren == null && _rc != null)
        SetError(_error + "\nWARNING: No sound block with 'SIREN' in name found");
	if (_followTP == null && _error == null)
        SetError(_error + $"\nWARNING: No LCD with '{followTPName}' in name found");
	
}




double CalculateUniversalImpactTime()
{
	
    if (_currentGravity.Length() < 0.1)
        return double.PositiveInfinity;
    
    double grav = _currentGravity.Length();
    double v = _downSpeed;
    double h = _currentHeight;
    
    double massTons = _shipMass / 1000.0;
    double massFactor = _massX + Math.Log10(1 + massTons / 100.0) * 5.0;
    
    // РАСЧЁТ ТОРМОЗНОГО ПУТИ
    // ТЕКУЩАЯ тяга вверх (по текущей ориентации) — для stop distance
	double thrustNow = GetThrustUpNow();

	// ПОТЕНЦИАЛ: лучшая сторона корпуса — для cannotStop
	double thrustBest = thrustNow;
	foreach (var kv in GetThrustByDirection())
		if (kv.Value > thrustBest) thrustBest = kv.Value;

	// cannotStop — по ПОТЕНЦИАЛУ
	_cannotStop = thrustBest < 1.0;

	// stopDistance — по ТЕКУЩЕЙ тяге (при перевороте = Infinity)
	_maxBrakeAccel = (thrustNow / Math.Max(1, _shipMass)) - grav;
	_stopDistance = double.PositiveInfinity;
	if (_maxBrakeAccel > 0.1 && v > 0.1)
	{
		_stopDistance = CalculateStopDistanceReal(v, h, thrustNow / _shipMass);
	}
    
    // БАЗОВЫЙ РАСЧЁТ UNI
	if (h < 2000 && v < 100)
		xH = _xa;
	else if (h < 4500 && v < 150)
		xH = _xb;
	else
		xH = _xc;
    double baseUni = 3.0 + grav * 0.7 + (v / 30) * _speedFactor - (h / (1000 * xH)) + massFactor;
	
	 // === НОВОЕ: radiusFactor ===
    double radiusFactor = 1.0;
    if (_planetRadius > 1 && v > 30) 
    {
        if (_planetRadius < 1e6)        radiusFactor = 1.2;   // Луна
        else if (_planetRadius < 3e6)   radiusFactor = 1.1;
        else if (_planetRadius < 5e6)   radiusFactor = 1.0;
    }
	else
		radiusFactor = 1.0;
    baseUni *= radiusFactor;
    
    // Коррекция на тормозной путь
    if (_stopDistance > (h - zapasSD) && v > 5)
    {
        double brakeRatio = _stopDistance / Math.Max(h - zapasSD, 1);
		baseUni *= (1 + Math.Min(brakeRatio, 3.0) * 0.5);
    }
    
    double uniImpact = baseUni * _uniMultiplier;
    
    if (uniImpact < 2.0) uniImpact = 2.0;
    if (uniImpact > 60.0) uniImpact = 60.0;
    
    return uniImpact;
}



// ПОЛУЧЕНИЕ ТОПЛИВА (ТОЛЬКО ВОДОРОД)

double GetFuelPercent()
{
    List<IMyGasTank> tanks = new List<IMyGasTank>();
    GridTerminalSystem.GetBlocksOfType(tanks, t => t.IsSameConstructAs(Me) && t.BlockDefinition.SubtypeName.Contains("Hydrogen"));
    
    if (tanks.Count == 0)
        return 0;
    
    double totalCapacity = 0;
    double totalFilled = 0;
    
    foreach (var tank in tanks)
    {
        totalCapacity += tank.Capacity;
        totalFilled += tank.FilledRatio * tank.Capacity;
    }
    
    return totalCapacity > 0 ? (totalFilled / totalCapacity) * 100 : 0;
}


// БАТАРЕИ (количество + процент заряда)

string GetBatteryInfo()
{
	_batteryInfoCacheTimer += Runtime.TimeSinceLastRun.TotalSeconds;
    if (_batteryInfoCacheTimer < BATTERY_CACHE_REFRESH && _batteryInfoCache != "")
        return _batteryInfoCache;
	
	_batteryInfoCacheTimer = 0;
    // Ищем группу "Battery"
    IMyBlockGroup group = GridTerminalSystem.GetBlockGroupWithName("Battery");
    
    if (group == null)
	{
		_batteryInfoCache = "N/A (no group)"; 
        return _batteryInfoCache;
	}
    
    // Получаем все блоки из группы
    List<IMyTerminalBlock> blocks = new List<IMyTerminalBlock>();
    group.GetBlocks(blocks);
    
    // Фильтруем только батареи
    List<IMyBatteryBlock> batteries = new List<IMyBatteryBlock>();
    foreach (var block in blocks)
    {
        IMyBatteryBlock battery = block as IMyBatteryBlock;
        if (battery != null)
            batteries.Add(battery);
    }
    
    if (batteries.Count == 0)
	{
		_batteryInfoCache = "N/A (0)";
        return _batteryInfoCache;
	}
    
    int working = 0;
    double totalStored = 0;
    double totalMax = 0;
    
    foreach (var b in batteries)
    {
        if (b.IsWorking) working++;
        totalStored += b.CurrentStoredPower;
        totalMax += b.MaxStoredPower;
    }
    
    double percent = totalMax > 0 ? (totalStored / totalMax) * 100 : 0;
    
	_batteryInfoCache = $"{percent:F0}% ({working}/{batteries.Count})";
    return _batteryInfoCache;
    //return $"{percent:F0}% ({working}/{batteries.Count})";
}

// РЕАКТОРЫ (Big + Small)

void RefreshReactorInfo()
{
    _reactorInfoCacheTimer += Runtime.TimeSinceLastRun.TotalSeconds;
    if (_reactorInfoCacheTimer < REACTOR_CACHE_REFRESH)
        return;

    _reactorInfoCacheTimer = 0;
    _reactorCountCache = 0;
    _reactorWorkingCache = 0;
    _reactorPowerMWCache = 0;

    IMyBlockGroup group = GridTerminalSystem.GetBlockGroupWithName("Reactors");
    if (group == null) return;

    List<IMyTerminalBlock> blocks = new List<IMyTerminalBlock>();
    group.GetBlocks(blocks);

    foreach (var b in blocks)
    {
        IMyReactor r = b as IMyReactor;
        if (r == null) continue;
        _reactorCountCache++;
        if (r.IsWorking)
        {
            _reactorWorkingCache++;
            _reactorPowerMWCache += r.CurrentOutput;
        }
    }
    _reactorPowerMWCache /= 1000000.0;
}


// РАСЧЁТ НЕМИНУЕМОГО ПАДЕНИЯ

string GetCrashStatus()
{
    if (_currentGravity.Length() < 0.1)
        return "SAFE (SPACE)";

    // Если дампферы выключены — не паникуем, просто предупреждаем
	double minSafeH = GetMinSafeHeightCached();
	
	 // Если мы в атмосфере, но у нас только ионные двигатели
    if (!_spaceMode && _atmoThrusters == 0 && _hydroThrusters == 0 && _ionThrusters > 0)
    {
        return "(Yellow) ION ONLY! NO ATMOSPHERIC THRUST!";
    }
	
	double radiusThreshold = 1.0;
	
	double seaLevelHeight;
    if (!_controller.TryGetPlanetElevation(MyPlanetElevation.Sealevel, out seaLevelHeight))
        seaLevelHeight = _currentHeight;
	
	double terrainHeight = seaLevelHeight - _currentHeight;
	if (_planetRadius > 1 && _downSpeed > 30) 
	{
		if (_planetRadius < 1e6)        radiusThreshold = 1.2;
		else if (_planetRadius < 3e6)   radiusThreshold = 1.1;
		else if (_planetRadius < 5e6)   radiusThreshold = 1.0;
	}
	
	double minSafeHSurface = (minSafeH > 0 && _planetDataReady)
        ? minSafeH - terrainHeight
        : minSafeH;


    // a_thrust — по ТЕКУЩЕЙ тяге
	double thrustNow = GetThrustUpNow();
	double a_thrust = thrustNow / Math.Max(1, _shipMass);

	// thrustBest
	double thrustBest = thrustNow;
	bool playerControlling = !Vector3D.IsZero(_controller.MoveIndicator);
	foreach (var kv in GetThrustByDirection())
		if (kv.Value > thrustBest) thrustBest = kv.Value;
	double StopDis = CalculateStopDistanceReal(_downSpeed, _currentHeight, thrustNow / _shipMass);
	double kf = 0;
	if (InvertedShip())
		kf = 1.20;
	else
		kf = 1.0;
	
	int kp = 3000;
	double StopCalc = (StopDis * radiusThreshold) * kf;
	
	bool graviDanger = _planetDataReady 
                   && minSafeH > 0
                   && (minSafeHSurface + kp) > _currentHeight
                   && (a_thrust < _currentGravity.Length() * 1.25); //1.25(запас тяги 125% относительно g)
	double percentMaxPole = 0;
	if (_planetDataReady && GravHeightForScript != 0 && GravHeightForScript != -1)
		percentMaxPole = (seaLevelHeight / GravHeightForScript) * 100;
	bool willCrash = (StopCalc > _currentHeight && _downSpeed > 3 && !playerControlling && percentMaxPole < 70);
    bool lowAlt = _currentHeight < 100 && _downSpeed > 20;
    bool critical = _currentHeight < 30 && _downSpeed > 10; 

    if (critical)
        return "(Red) CRITICAL!";
	else if (graviDanger && gravitationDanger)
		return "(Blue) GRAV CRUSH!";
    else if (_cannotStop)
        return "(Red) CAN'T STOP!";
    else if (willCrash)
        return "(Orange) WILL CRASH!";
	else if (InvertedShip()) 
		return "(Yellow) FLIPPED!";   // перевёрнут, но можешь развернуться
    else if (lowAlt)
        return "(Yellow) LOW ALT!";
	else if (!_controller.DampenersOverride)
        return "(Yellow) DAMPERS OFF!";
    else
        return "SAFE";
}



void SaveSettings()
{
    // Основные настройки
    string baseSettings = 
        $"{_sirenMinHeight};{_uniMultiplier};{_massX};{_autoBrake};{_uniAuto};" +
        $"{_debugMode};{_manualTime};{_speedFactor};{safetyMargin};{_xhProfile};" +
        $"{_debugSize};{_gravitySize};{_spaceSize}";
    
    // Флаги LCD (превращаем в строку)
    string flags = $"{_showMass},{_showDampners},{_showFuel},{_showBattery},{_showReactors}," +
                   $"{_showHeight},{_showDownSpeed},{_showAccel},{_showGravity},{_showMode}," +
                   $"{_showImpactTime},{_showStatus},{_showImpactMode},{_showUniImpact}," +
                   $"{_showX},{_showAutoBrake},{_showLandingH},{_showName}";
    
    Storage = baseSettings + "|" + flags;
}


void SetXHProfile(string profile)
{
    _xhProfile = profile;
    switch (profile)
    {
        case "a":   // agressive
            _xa = 0.75;
            _xb = 0.90;
            _xc = 1.0;
            break;
        case "na":  // non agressive
            _xa = 0.25;
            _xb = 0.50;
            _xc = 1.0;
            break;
        default:    // standart
            _xa = 0.5;
            _xb = 0.75;
            _xc = 1.0;
            break;
    }
    Echo($"XH Profile: {profile.ToUpper()} (xa:{_xa}, xb:{_xb}, xc:{_xc})");
}

// ========== АВТОПИЛОТ ==========


void StopAutopilot()
{
    if (_rc == null)
    {
        SetMessage("[-] RC не найден");
        return;
    }
    _rc.SetAutoPilotEnabled(false);
    SetMessage("[X] Автопилот остановлен");
}


void ShowAutopilotStatus()
{
    string msg = "\n=== АВТОПИЛОТ ===\n";
    msg += $"RC: {(_rc != null ? "[+]" : "[-]")}\n";
    msg += $"Точка: {(_hasTarget ? "[+]" : "[-]")}\n";
    if (_hasTarget)
    {
        msg += $"X: {_targetGPS.X:F0} Y: {_targetGPS.Y:F0} Z: {_targetGPS.Z:F0}\n";
        if (_rc != null)
        {
            double dist = Vector3D.Distance(_rc.GetPosition(), _targetGPS);
            msg += $"Дистанция: {dist:F0} м\n";
        }
    }
    msg += $"Автопилот: {(_rc != null && _rc.IsAutoPilotEnabled ? "ВКЛ" : "ВЫКЛ")}";
    SetMessage(msg); // ← Один вызов, таймер сброшен
}

// ========== GPS POINTS ==========
void UpdateAutopilot()
{
    // Автоматическое отключение при достижении цели
    if (_hasTarget && _rc != null && _rc.IsAutoPilotEnabled)
    {
        double dist = Vector3D.Distance(_rc.GetPosition(), _targetGPS);
        if (dist < 5)
        {
            _rc.SetAutoPilotEnabled(false);
            SetMessage("[!] ЦЕЛЬ ДОСТИГНУТА!");
        }
    }
}

double GetDistanceToTarget()
{
    if (_rc == null || !_hasTarget) return -1;
    return Vector3D.Distance(_rc.GetPosition(), _targetGPS);
}



//message cleaner
void UpdateMessages()
{
    if (_message != null || _error != null)
    {
        _msgTimer += Runtime.TimeSinceLastRun.TotalSeconds;
        if (_msgTimer >= MSG_CLEAR)
        {
            _message = null;
            _error = null;
            _msgTimer = 0;
        }
    }
    else _msgTimer = 0;
}

void SetMessage(string msg)
{
    _message = msg;
    _msgTimer = 0;
}

void SetError(string err)
{
    _error = err;
    _msgTimer = 0;
}



void SpeedMatcher()
{
	
	// Если идет манёвр объезда (ЭТАПЫ 1 и 2) — не мешаем!
    if (_dodgePhase == 1) 
        return;

    if (!_shouldMatchSpeed)
    {
        foreach (var t in _thrusters)
            t.ThrustOverridePercentage = 0f;
        return;
    }

    if (_controller == null) return;

    Vector3D myVelocity = _controller.GetShipVelocities().LinearVelocity;
    Vector3D relativeVelocity = myVelocity - _targetVelocityVec;

    // Получаем направление ввода от игрока (WASD)
    Vector3D inputVec = _controller.MoveIndicator;
    Vector3D desiredDirectionVec = Vector3D.TransformNormal(inputVec, _controller.WorldMatrix);

    // Применяем тягу
    ApplyThrust(_thrusters, relativeVelocity, desiredDirectionVec, _controller);
}



// ========== SELF SPEED THRUST ==========
void ApplyThrust(List<IMyThrust> thrusters, Vector3D travelVec, Vector3D desiredDirectionVec, IMyShipController controller)
{
    if (controller == null || thrusters == null || thrusters.Count == 0)
        return;

    double mass = controller.CalculateShipMass().PhysicalMass;
    Vector3D gravity = controller.GetNaturalGravity();

    // Требуемая тяга: 2 * ошибка скорости + компенсация гравитации
    Vector3D desiredThrust = mass * (2.0 * travelVec + gravity);
    Vector3D thrustToApply = desiredThrust;

    // Если игрок что-то нажимает (WASD) — убираем компоненту в этом направлении
    if (!Vector3D.IsZero(desiredDirectionVec))
    {
        thrustToApply = VectorRejection(desiredThrust, desiredDirectionVec);
    }

    foreach (var t in thrusters)
    {
        if (!t.IsWorking)
        {
            t.ThrustOverridePercentage = 0f;
            continue;
        }

        // Если двигатель направлен в сторону ввода игрока — включаем на 100%
        if (Vector3D.Dot(t.WorldMatrix.Backward, desiredDirectionVec) > Math.Cos(Math.PI / 4))
        {
            t.ThrustOverridePercentage = 1f;
        }
        // Если дампферы включены и двигатель может помочь — распределяем тягу
        else if (controller.DampenersOverride && Vector3D.Dot(t.WorldMatrix.Forward, thrustToApply) > 0)
        {
            double neededThrust = Vector3D.Dot(thrustToApply, t.WorldMatrix.Forward);
            double outputProportion = MathHelper.Clamp(neededThrust / t.MaxEffectiveThrust, 0, 1);
            t.ThrustOverridePercentage = (float)outputProportion;
            thrustToApply -= t.WorldMatrix.Forward * outputProportion * t.MaxEffectiveThrust;
        }
        else
        {
            t.ThrustOverridePercentage = 0.000001f; // Почти 0, но не 0 (чтобы не отключались)
        }
    }
}

// Вспомогательная функция — убирает проекцию вектора a на вектор b
Vector3D VectorRejection(Vector3D a, Vector3D b)
{
    if (Vector3D.IsZero(b))
        return a;
    return a - Vector3D.Dot(a, b) / Vector3D.Dot(b, b) * b;
}




void UpdateFollowingTP()
{
    if (_followTP == null || _controller == null)
        return;

    _followTP.ContentType = ContentType.TEXT_AND_IMAGE;
    _followTP.Font = "Monospace";
    _followTP.FontSize = 0.85f;

    // SELF выключен
    if (!_shouldMatchSpeed)
    {
        _followTP.FontColor = Color.Gray;

        _followTP.WriteText(
            "=========================================\n" +
            "             FOLLOWING / SELF\n" +
            "=========================================\n" +
            "STATUS:       OFF\n" +
            "\n" +
            "Use SELF to capture\n" +
            "current velocity.\n" +
            "\n" +
            "CLEARSELF - stop matching\n" +
            "========================================="
        );

        return;
    }

    Vector3D currentVelocity =
        _controller.GetShipVelocities().LinearVelocity;

    Vector3D relativeVelocity =
        currentVelocity - _targetVelocityVec;

    double targetSpeed = _targetVelocityVec.Length();
    double currentSpeed = currentVelocity.Length();
    double error = relativeVelocity.Length();

    double match = 100.0;

    if (targetSpeed > 0.01)
    {
        match = 100.0 - (error / targetSpeed * 100.0);
        match = MathHelper.Clamp(match, 0.0, 100.0);
    }

    string status;

    if (error < 0.5)
        status = "LOCKED";
    else if (error < 2.0)
        status = "MATCHING";
    else
        status = "CORRECTING";

    string thrustStatus =
        error < 0.5 ? "HOLD" : "ACTIVE";

    _followTP.FontColor =
        error < 0.5 ? Color.Green :
        error < 2.0 ? Color.Yellow :
        Color.Red;

    string output =
        "=========================================\n" +
        "             FOLLOWING / SELF\n" +
        "=========================================\n" +
        $"STATUS:       {status}\n" +
        "\n" +
        $"TARGET:       {targetSpeed:F1} m/s\n" +
		$"MAX SPEED:    {MAX_CRUISE_SPEED} m/s\n" +
        $"CURRENT:      {currentSpeed:F1} m/s\n" +
        $"ERROR:        {error:F2} m/s\n" +
        $"MATCH:        {match:F1}%\n" +
        "\n" +
        $"THRUST:       {thrustStatus}\n" +
        "=========================================";

    _followTP.WriteText(output);
}


// ========== SELF SPEED CONTROL ==========

void ClearSelfSpeed()
{
    _shouldMatchSpeed = false;
    _targetVelocityVec = Vector3D.Zero;

    foreach (var thruster in _thrusters)
        thruster.ThrustOverridePercentage = 0f;
	if (_wasInCruise)
		SetMessage("Self Speed очищена");
}


void SavePoint(string name)
{
    if (_rc == null)
    {
        SetMessage("[-] RC не найден");
        return;
    }
    
    Vector3D pos = _rc.GetPosition();
    _gpsPoints[name] = pos;
    _hasTarget = true;
    _targetGPS = pos;
    _currentTargetName = name;
    
    _rc.AddWaypoint(pos, name);  // ← ТОЧКА ДОБАВЛЯЕТСЯ В RC
    
    SetMessage($"[+] Точка '{name}' сохранена: {pos.X:F0} {pos.Y:F0} {pos.Z:F0}");
}

void GoToPosition()
{
    if (_rc == null)
    {
        SetMessage("[-] RC не найден");
        return;
    }
    
    if (!_hasTarget)
    {
        SetMessage("[-] Нет сохранённой точки! Сначала используйте 'save'");
        return;
    }
    
    // Просто включаем автопилот к уже существующей точке
    _rc.SetAutoPilotEnabled(true);
    
    double dist = Vector3D.Distance(_rc.GetPosition(), _targetGPS);
    SetMessage($"[>] Летим к {_currentTargetName}, дистанция: {dist:F0} м");
}



void DeleteWaypoints()
{
    if (_rc == null)
    {
        SetMessage("[-] RC не найден");
        return;
    }
	
    
    // Очищаем все точки в Remote Control
    _rc.ClearWaypoints();
    
    // Очищаем словарь точек в скрипте
    _gpsPoints.Clear();
    
    // Сбрасываем текущую цель
    _hasTarget = false;
    _targetGPS = Vector3D.Zero;
    _currentTargetName = "";
    
    SetMessage("[-] Все точки удалены");
}


// Единая функция TWR. manual = false — тихий расчёт (для автоматики).
// manual = true — плюс Echo, SetMessage, TWR = результат (для команды twr:).
double GetTWR(double g, string direction, bool manual)
{
    if (_controller == null)
    {
        if (manual) SetMessage("[-] Контроллер не найден");
        return 0;
    }

    Vector3D dirVec;
    string dirName;
    switch (direction)
    {
        case "U": dirVec = _controller.WorldMatrix.Up;    dirName = "UP";       break;
        case "D": dirVec = -_controller.WorldMatrix.Up;   dirName = "DOWN";     break;
        case "L": dirVec = -_controller.WorldMatrix.Right; dirName = "LEFT";    break;
        case "R": dirVec = _controller.WorldMatrix.Right; dirName = "RIGHT";    break;
        case "F": dirVec = _controller.WorldMatrix.Forward; dirName = "FORWARD"; break;
        case "B": dirVec = -_controller.WorldMatrix.Forward; dirName = "BACKWARD"; break;
        default:
            if (manual) SetError($"Unknown direction: {direction}. Use U,D,L,R,F,B");
            return 0;
    }
	
	if (manual) dirVec = -dirVec;

    double totalThrust = 0;
    foreach (var t in _thrusters)
    {
        if (!t.IsWorking) continue;
        double dot = Vector3D.Dot(ThrustDir(t), dirVec);
        if (dot > 0.3)
            totalThrust += t.MaxEffectiveThrust * dot;
    }

    if (totalThrust < 1)
    {
        if (manual) SetMessage($"[-] Нет двигателей в направлении {dirName}!");
        return 0;
    }

    double mass = _controller.CalculateShipMass().PhysicalMass;
    double twr = totalThrust / (mass * g);

    if (manual)
    {
        TWR = twr;

        string status = (TWR >= 1.0) ? "(Yes)" : "(No)";

        string msg = $"[\nTWR:{TWR:F2} | Thr:{totalThrust/1000000:F2} MN\n{status}]";
        Echo(msg);
        SetMessage(msg);
    }

    return twr;
}




Dictionary<string, double> GetThrustByDirection()
{
    RefreshThrustByDirection();
    return _thrustByDirCache;
}

void RefreshThrustByDirection()
{
    _thrustByDirCacheTimer += Runtime.TimeSinceLastRun.TotalSeconds;
    if (_thrustByDirCacheTimer < THRUST_CACHE_REFRESH)
        return;
    _thrustByDirCacheTimer = 0;

    // Обнуляем значения, но НЕ создаём новый словарь
    _thrustByDirCache["Up"] = 0;
    _thrustByDirCache["Down"] = 0;
    _thrustByDirCache["Left"] = 0;
    _thrustByDirCache["Right"] = 0;
    _thrustByDirCache["Forward"] = 0;
    _thrustByDirCache["Backward"] = 0;

    if (_controller == null) return;

    MatrixD world = _controller.WorldMatrix;

    foreach (var t in _thrusters)
    {
        if (!t.IsWorking) continue;

        Vector3D thrustDir = ThrustDir(t);

        double up = Vector3D.Dot(thrustDir, world.Up);
        double right = Vector3D.Dot(thrustDir, world.Right);
        double forward = Vector3D.Dot(thrustDir, world.Forward);

        double max = Math.Max(Math.Abs(up), Math.Max(Math.Abs(right), Math.Abs(forward)));
		
		if (max < 0.1) continue;

        if (Math.Abs(up) == max)
            _thrustByDirCache[up > 0 ? "Up" : "Down"] += t.MaxEffectiveThrust;
        else if (Math.Abs(right) == max)
            _thrustByDirCache[right > 0 ? "Right" : "Left"] += t.MaxEffectiveThrust;
        else if (Math.Abs(forward) == max)
            _thrustByDirCache[forward > 0 ? "Forward" : "Backward"] += t.MaxEffectiveThrust;
    }
	double total =
		_thrustByDirCache["Up"] + _thrustByDirCache["Down"] +
		_thrustByDirCache["Left"] + _thrustByDirCache["Right"] +
		_thrustByDirCache["Forward"] + _thrustByDirCache["Backward"];

	if (total <= 0.5)
		return;
}

void AutoOrientToGravity()
{
    if (_controller == null || _gyros.Count == 0) return;
    if (!_autoOrient) return;

    Vector3D gravity = _controller.GetNaturalGravity();
    if (gravity.LengthSquared() < 0.01) return;

    Vector3D velocity = _currentVelocity;
    //if (velocity.LengthSquared() < 0.01) return;

	Vector3D downDir = Vector3D.Normalize(_currentGravity);
	Vector3D targetDir = downDir;
    targetDir.Normalize();

    var thrusts = GetThrustByDirection();
    string bestDir = "";
    double maxThrust = 0;
    foreach (var kvp in thrusts)
    {
        if (kvp.Value > maxThrust) { maxThrust = kvp.Value; bestDir = kvp.Key; }
    }
    if (maxThrust < 0.1) return;

    Vector3D currentDir;
    switch (bestDir)
    {
        case "Up":       currentDir = _controller.WorldMatrix.Up; break;
        case "Down":     currentDir = -_controller.WorldMatrix.Up; break;
        case "Right":    currentDir = _controller.WorldMatrix.Right; break;
        case "Left":     currentDir = -_controller.WorldMatrix.Right; break;
        case "Forward":  currentDir = _controller.WorldMatrix.Forward; break;
        case "Backward": currentDir = -_controller.WorldMatrix.Forward; break;
        default: return;
    }
    currentDir.Normalize();

    // === ФОРМУЛА ===
    // 1. Ошибка от 0 до 1 (0 = навелись, 1 = смотрим ровно назад)
    double dot = Vector3D.Dot(currentDir, targetDir);
    dot = MathHelper.Clamp(dot, -1.0, 1.0);
    double targetPercent = (1.0 - dot) / 2.0;
	errorPforLCD = targetPercent;

    // 2. Искусственный диапазон [-2, +2]
	double errorPercent = 1.0 - targetPercent;

    double speed = (errorPercent * maxSpeed) + min_GyroSpeed;

    // 3. Ось вращения
    Vector3D axis = Vector3D.Cross(currentDir, targetDir);
    if (axis.LengthSquared() < 0.0001)
    {
        axis = Vector3D.Cross(currentDir, _controller.WorldMatrix.Up);
        if (axis.LengthSquared() < 0.0001) axis = Vector3D.Cross(currentDir, _controller.WorldMatrix.Right);
    }
    axis.Normalize();

    // 4. Вектор вращения = ось * скорость
    Vector3D worldRotation = axis * speed;

    // 5. Применяем к гироскопам с жёстким Clamp [-2, +2]
    foreach (var gyro in _gyros)
    {
        Vector3D localRotation = Vector3D.TransformNormal(worldRotation, MatrixD.Transpose(gyro.WorldMatrix));

        gyro.GyroOverride = true;
        if (targetPercent >= ALIGN_EPS)
		{
			gyro.Roll = 0f;
			gyro.Yaw = 0f;
			gyro.Pitch = 0f;
			gyro.GyroOverride = false;
		}
		else
		{
			gyro.Pitch = (float)MathHelper.Clamp(localRotation.X, -maxSpeed, maxSpeed);
			gyro.Yaw  = (float)MathHelper.Clamp(localRotation.Y, -maxSpeed, maxSpeed);
			gyro.Roll = -(float)MathHelper.Clamp(localRotation.Z, -maxSpeed, maxSpeed);
		}
    }
}

long RaycastForward()
{
	
	// ===== ПРОВЕРКА: ЕСТЬ ЛИ RC =====
    if (_rc == null)
    {
        Echo("Raycast: RC is null!");
        return 0;
    }

    // ===== ПРОВЕРКА: РАБОТАЕТ ЛИ RC =====
    if (!_rc.IsWorking)
    {
        Echo("Raycast: RC not working!");
        ClearSelfSpeed();
        return 0;
    }
	
    _raycastTimer += Runtime.TimeSinceLastRun.TotalSeconds;

    if (_raycastTimer < _raycastInterval)
        return _lastTargetId;

    _raycastTimer = 0;

    // ===== HAVE CAMERAS? =====
    if (_fsCameras == null || _fsCameras.Count == 0)
    {
        return 0;
    }

	double speed = _rc.GetShipVelocities().LinearVelocity.Length();
	if (speed <= 7.0)
	{
		_raycastDistance = 150;
		_raycastInterval = 1.0;
	}
	
	else
	{
		_raycastDistance = speed * 30.0;
		_raycastDistance = MathHelper.Clamp(_raycastDistance, 500.0, 9000.0);

    _raycastInterval = 100.0 / speed;
    _raycastInterval = MathHelper.Clamp(_raycastInterval, 0.15, 1.0);
	}
    if (_fsCameras.Count == 0)
        return 0;

    //mov dir
    Vector3D forwardDir =
        GetMovementDirection();

    if (Vector3D.IsZero(forwardDir))
        return _lastTargetId;

    foreach (var cam in _fsCameras)
    {
        if (!cam.IsWorking || cam.Closed)
            continue;

        if (!cam.CanScan(_raycastDistance))
            continue;
        Vector3D cameraDir = cam.WorldMatrix.Forward;
        double dot = Vector3D.Dot(cameraDir, forwardDir);





        Vector3D camPos =
            cam.GetPosition();

        MatrixD camMatrix =
            cam.WorldMatrix;


        // mov dir
        // Преобразуем в local cord камеры

        Vector3D localDir =
            Vector3D.TransformNormal(
                -forwardDir,
                MatrixD.Transpose(camMatrix)
            );


        float pitch =
            (float)(
                Math.Atan2(
                    -localDir.Y,
                    localDir.Z
                )
                * 180.0 / Math.PI
            );


        float yaw =
			(float)(
				Math.Atan2(
					-localDir.X,
					localDir.Z
				)
				* 180.0 / Math.PI
			);


        MyDetectedEntityInfo detected =
            cam.Raycast(
                _raycastDistance,
                pitch,
                yaw
            );
        switch (bestSide)
        {
            case "Left": dodgeYaw = yaw - 1.5f; break;
            case "Right": dodgeYaw = yaw + 1.5f; break;
            case "Up": dodgePitch = pitch - 1.5f; break;
            case "Down": dodgePitch = pitch + 1.5f; break;
        }
        if (_dodgePhase == 1)
        {
            MyDetectedEntityInfo dodgeRaycast =
                cam.Raycast(_raycastDistance / 2, dodgePitch, dodgeYaw);
            detected = dodgeRaycast;
        }
        if (!detected.IsEmpty() && detected.EntityId == _ownGridId)
            continue;


        if (!detected.IsEmpty() && detected.EntityId != 0 && detected.EntityId != _ownGridId)
		{
			_lastTargetId = detected.EntityId;
			_lastTargetPosition = detected.Position;
			_lastDetectedInfo = detected;
			_targetLostTimer = 0;

			Vector3D hitPos = detected.HitPosition ?? detected.Position;
			_lastTargetDistance = Vector3D.Distance(camPos, hitPos);
			
			SendTargetToIGC();
			return _lastTargetId;
		}
    }
	_targetLostTimer += _raycastInterval;
	if (_targetLostTimer >= TARGET_LOST_SECONDS)
    {
        _lastTargetId = 0;
        _lastTargetDistance = 0;
        _targetLostTimer = 0;
    }
	return _lastTargetId;
}


// НАПРАВЛЕНИЕ ДВИЖЕНИЯ

Vector3D GetMovementDirection()
{
    if (_rc == null ||
        !_rc.IsWorking)
        return Vector3D.Zero;


    Vector3D velocity =
        _rc.GetShipVelocities().LinearVelocity;


    // Если почти стоим

    if (velocity.LengthSquared() < 1.0)
        return Vector3D.Zero;


    // Только mov dir

    return Vector3D.Normalize(velocity);
}







void SendTargetToIGC()
{
    if (_lastTargetId == 0) return;

    byte relation = 0;
    
    // Определяем отношение
    switch (_lastDetectedInfo.Relationship)
    {
        case MyRelationsBetweenPlayerAndBlock.Owner:
        case MyRelationsBetweenPlayerAndBlock.Friends:
        case MyRelationsBetweenPlayerAndBlock.FactionShare:
            relation = (byte)TargetRelation.Friendly;
            break;
            
        case MyRelationsBetweenPlayerAndBlock.Enemies:
            relation = (byte)TargetRelation.Enemy;
            break;
            
        default:
            relation = (byte)TargetRelation.Neutral;
            break;
    }
    
    // Определяем тип
    switch (_lastDetectedInfo.Type)
    {
        case MyDetectedEntityType.LargeGrid:
            relation |= (byte)TargetRelation.LargeGrid;
            break;
            
        case MyDetectedEntityType.SmallGrid:
            relation |= (byte)TargetRelation.SmallGrid;
            break;
            
        case MyDetectedEntityType.Asteroid:
            relation = (byte)TargetRelation.Asteroid; // Астероид не враг
            break;
            
        case MyDetectedEntityType.Planet:
            //relation = (byte)TargetRelation.Asteroid; // Планета как астероид
            break;
            
        case MyDetectedEntityType.Missile:
            relation |= (byte)TargetRelation.Missile;
            break;
            
        default:
            relation |= (byte)TargetRelation.Other;
            break;
    }
    
    // Радиус цели
    double radiusSq = _lastDetectedInfo.BoundingBox.HalfExtents.LengthSquared();
    
    var data = MyTuple.Create(
        relation,
        _lastTargetId,
        _lastTargetPosition,
        radiusSq
    );
    
    IGC.SendBroadcastMessage("IGC_IFF_MSG", data);
}

// Вспомогательный метод для отображения типа
string GetRelationName(byte relation)
{
    TargetRelation rel = (TargetRelation)relation;
    string name = "";
    
    if ((rel & TargetRelation.Asteroid) != 0) name = "Asteroid";
    else if ((rel & TargetRelation.Missile) != 0) name = "Missile";
    else if ((rel & TargetRelation.LargeGrid) != 0) name = "LargeGrid";
    else if ((rel & TargetRelation.SmallGrid) != 0) name = "SmallGrid";
    else name = "Other";
    
    if ((rel & TargetRelation.Enemy) != 0) name += " Enemy";
    else if ((rel & TargetRelation.Friendly) != 0) name += " Friendly";
    else if ((rel & TargetRelation.Neutral) != 0) name += " Neutral";
    
    return name;
}


Vector3D RotateVectorByAngle(Vector3D vector, Vector3D axis, double angleDegrees)
{
    // Конвертируем градусы в радианы
    double angleRad = angleDegrees * Math.PI / 180.0;
    
    // Нормализуем ось вращения
    Vector3D normalizedAxis = Vector3D.Normalize(axis);
    
    // Формула Родрига для вращения вектора
    Vector3D rotated = vector * Math.Cos(angleRad) +
                       Vector3D.Cross(normalizedAxis, vector) * Math.Sin(angleRad) +
                       normalizedAxis * Vector3D.Dot(normalizedAxis, vector) * (1 - Math.Cos(angleRad));
    
    return rotated;
}



Vector3D GetAvoidDirection(string hitSide, double angleDegrees = 15.0)
{
    if (_controller == null)
        return Vector3D.Zero;

    Vector3D toSide = _sidePoint - _controller.GetPosition();

    if (toSide.LengthSquared() < 0.0001)
        return Vector3D.Zero;

    toSide.Normalize();

    Vector3D axis;
    double angle = angleDegrees;

    switch (hitSide)
    {
        case "L":
            axis = _controller.WorldMatrix.Up;
            break;

        case "R":
            axis = _controller.WorldMatrix.Up;
            angle = -angleDegrees;
            break;

        case "U":
            axis = _controller.WorldMatrix.Right;
            angle = -angleDegrees;
            break;

        case "D":
            axis = _controller.WorldMatrix.Right;
            break;

        default:
            return toSide;
    }

    return Vector3D.Normalize(
        RotateVectorByAngle(toSide, axis, angle)
    );
}

void CalculateNeedByHit()
{
    _needUp = 0;
    _needDown = 0;
    _needLeft = 0;
    _needRight = 0;

    if (_controller == null || _lastDetectedInfo.IsEmpty())
        return;

    MyDetectedEntityInfo info = _lastDetectedInfo;

    // Точка попадания луча (если нет — берём центр цели)
    Vector3D hitPos = info.HitPosition ?? info.Position;

    Vector3D min = info.BoundingBox.Min;
    Vector3D max = info.BoundingBox.Max;

    MatrixD w = _controller.WorldMatrix;

    // Проецируем все 8 углов AABB на оси корабля (Up, Right)
    // и находим границы цели в этих осях
    double minUp = double.MaxValue, maxUp = double.MinValue;
    double minRight = double.MaxValue, maxRight = double.MinValue;

    for (int i = 0; i < 8; i++)
    {
        Vector3D corner = new Vector3D(
            (i & 1) == 0 ? min.X : max.X,
            (i & 2) == 0 ? min.Y : max.Y,
            (i & 4) == 0 ? min.Z : max.Z
        );

        double u = Vector3D.Dot(corner, w.Up);
        double r = Vector3D.Dot(corner, w.Right);

        if (u < minUp) minUp = u;
        if (u > maxUp) maxUp = u;
        if (r < minRight) minRight = r;
        if (r > maxRight) maxRight = r;
    }

    // Точка попадания в осях корабля
    double hitUp = Vector3D.Dot(hitPos, w.Up);
    double hitRight = Vector3D.Dot(hitPos, w.Right);

    // need = сколько надо сместиться, чтобы выйти за границу + запас
    _needUp    = Math.Max(0, maxUp - hitUp)       + safetyMargin;
    _needDown  = Math.Max(0, hitUp - minUp)       + safetyMargin;
    _needRight = Math.Max(0, maxRight - hitRight) + safetyMargin;
    _needLeft  = Math.Max(0, hitRight - minRight) + safetyMargin;
}




string SelectBestDodgeSide()
{
    if (_controller == null)
        return "";

    double m = Math.Max(1, _shipMass);
    var thrusts = GetThrustByDirection();

    // need по сторонам
    var needs = new Dictionary<string, double>
    {
        {"Up",    _needUp},
        {"Down",  _needDown},
        {"Left",  _needLeft},
        {"Right", _needRight}
    };

    string best = "";
    double bestT = double.PositiveInfinity;

    foreach (var kvp in needs)
    {
        string side = kvp.Key;
        double need = kvp.Value;
        double F = thrusts[side];

        if (F < 1)
            continue;

        if (need < 1)
            continue;

        double a = F / m;
        double t = Math.Sqrt(2.0 * need / a);

        if (t < bestT)
        {
            bestT = t;
            best = side;
        }
    }

    return best;
}



void DodgeSideways()
{
    Vector3D worldVelocity = _controller.GetShipVelocities().LinearVelocity;
    Vector3D thrustSumVector = _thrustCalculator.GetThrustInDirection(worldVelocity);

    double sideSpeed = Vector3D.Dot(worldVelocity, _dodgeSideDir);
    double sideThrust = Vector3D.Dot(thrustSumVector, _dodgeSideDir);

    double acceleration = Math.Abs(sideThrust) / _shipMass;
    double timeToStop = acceleration > 0 ? Math.Abs(sideSpeed) / acceleration : 0;
    double stopDist = Math.Abs(sideSpeed) * timeToStop
                    - 0.5 * acceleration * timeToStop * timeToStop;
    if (_controller == null || bestSide == "") return;

    if (_dodgePhase == 0)
    {
        _dodgeSideDir = Vector3D.Zero;
        switch (bestSide)
        {
            case "Up":    _dodgeSideDir = _controller.WorldMatrix.Up; break;
            case "Down":  _dodgeSideDir = -_controller.WorldMatrix.Up; break;
            case "Right": _dodgeSideDir = _controller.WorldMatrix.Right; break;
            case "Left":  _dodgeSideDir = -_controller.WorldMatrix.Right; break;
        }
        _dodgeNeed = ((bestSide == "Up") ? _needUp :
                     (bestSide == "Down") ? _needDown :
                     (bestSide == "Left") ? _needLeft : _needRight) + 80.0;

        _originalVelocity = _currentVelocity;
        _dodgeStartPos = _controller.GetPosition();
        
        _dodgeTimer = 0.0;
        _dodgePhase = 1;
    }

    if (_dodgePhase == 1)
    {
        _dodgeTimer += Runtime.TimeSinceLastRun.TotalSeconds;
        
        Vector3D delta = _controller.GetPosition() - _dodgeStartPos;
        double sideOffset = Vector3D.Dot(delta, _dodgeSideDir);
		sideOffset = Math.Abs(sideOffset);

        if (sideOffset >= _dodgeNeed || _dodgeTimer > 40)
        {
			foreach (var t in _thrusters)
				t.ThrustOverridePercentage = 0f;
            _dodgePhase = 2;
            _dodgeTimer = 0.0;
        }
        else
        {
            double remaining = _dodgeNeed - sideOffset;


            // Если мы в зоне торможения (осталось меньше 100 м или уже перелетели
            if (remaining < _dodgeNeed)
            {
                if (remaining > stopDist)
                {
                    // Если мы далеко от точки — летим на полную
                    foreach (var t in _thrusters)
                    {
                        if (!t.IsWorking) continue;
                        double dot = Vector3D.Dot(ThrustDir(t), _dodgeSideDir);
                        t.ThrustOverridePercentage = (dot > 0.5) ? 1f : 0f;
                    }
                    return;
                }
                else if(remaining < stopDist)
                {
                    // Если ещё не перелетели — плавно тормозим
                    double throttle = Math.Max(0.1, remaining / 100.0);
                    foreach (var t in _thrusters)
                    {
                        if (!t.IsWorking) continue;
                        double dot = Vector3D.Dot(ThrustDir(t), _dodgeSideDir);
                        t.ThrustOverridePercentage = (dot < 0.5) ? (float)throttle : 0f;
                    }
                    return;
                }
            }

        }
    }

	if (_dodgePhase == 2)
	{
		_shouldMatchSpeed = true;
		_targetVelocityVec = _originalVelocity;

		double origSpd = _originalVelocity.Length();
		if (origSpd > MAX_CRUISE_SPEED)
		{
			_targetVelocityVec = Vector3D.Normalize(_originalVelocity) * MAX_CRUISE_SPEED;
		}

		Vector3D currentVel = _controller.GetShipVelocities().LinearVelocity;
		Vector3D relativeVel = currentVel - _targetVelocityVec;

		if (relativeVel.Length() < 1.5)
		{
			_dodgePhase = 0;
		}
		
		return;
	}
}





bool CheckObjectDodge()
{
    if (_lastTargetId == 0 || bestSide == "")
    {
        _tImpact = 0;
        _canDodge = false;
        return false;
    }

	 if (_lastDetectedInfo.Type != MyDetectedEntityType.Asteroid)
    {
        _tImpact = 0;
        _canDodge = false;
        return false;
    }

    double speed = _currentVelocity.Length();
    if (speed < 0.5)
    {
        _canDodge = false;
        return false;
    }

    _tImpact = _lastTargetDistance / Math.Max(0.1, speed);

    var thrusts = GetThrustByDirection();
    double F = thrusts[bestSide];
    double need = (bestSide == "Up")   ? _needUp   :
                  (bestSide == "Down") ? _needDown :
                  (bestSide == "Left") ? _needLeft : _needRight;

    if (F < 1 || need < 1)
    {
        _canDodge = false;
        return false;
    }

    _tDodge = Math.Sqrt(2.0 * need / (F / Math.Max(1, _shipMass)));
    _canDodge = _tDodge < _tImpact;

    double totalThrustBrake = 0;
    Vector3D moveDir = Vector3D.Normalize(_currentVelocity);
    foreach (var t in _thrusters)
    {
        if (!t.IsWorking) continue;
        double dot = Vector3D.Dot(t.WorldMatrix.Forward, moveDir);
        if (dot < 0) totalThrustBrake += t.MaxEffectiveThrust * Math.Abs(dot);
    }
    double brakeAccelObj = totalThrustBrake / Math.Max(1, _shipMass);
    double stopDistObj = brakeAccelObj > 0.01
        ? (speed * speed) / (2.0 * brakeAccelObj)
        : double.PositiveInfinity;
    double totalStopDistObj = speed * 4.0 + stopDistObj;

    bool dodgeDanger = (!_canDodge && _tImpact > 0 && _tImpact < 2.0)
                    || (!double.IsInfinity(totalStopDistObj)
                        && _lastTargetDistance < (totalStopDistObj + safetyMargin));

    return dodgeDanger;
}


void RunObjectDodge(bool dodgeDanger)
{
    bool isCruise = _shouldMatchSpeed || (_dodgePhase > 0);

    if (dodgeDanger)
    {
        if (_autoBrake)
        {
            if (isCruise)
            {
                if (_dodgePhase == 0) ClearSelfSpeed();
                DodgeSideways();
            }
            else
            {
                _controller.DampenersOverride = true;
            }
        }
    }
    else
	{
		if (_dodgePhase > 0)
		{
			if (bestSide == "")
			{
				_dodgePhase = 0;
				_dodgeTimer = 0.0;
			}
			else
			{
				DodgeSideways();
			}
		}
	}
}







bool IsDodgeableType(MyDetectedEntityType t)
{
    return t == MyDetectedEntityType.Asteroid ||
           t == MyDetectedEntityType.LargeGrid ||
           t == MyDetectedEntityType.SmallGrid;
}




bool IsOrientationComplete()
{
    if (_controller == null) return true;

    Vector3D gravity = _controller.GetNaturalGravity();
    if (gravity.LengthSquared() < 0.01) return true;

    Vector3D downDir = Vector3D.Normalize(gravity);

    var thrusts = GetThrustByDirection();
    string bestDir = "";
    double maxThrust = 0;
    foreach (var kvp in thrusts)
    {
        if (kvp.Value > maxThrust) { maxThrust = kvp.Value; bestDir = kvp.Key; }
    }
    if (maxThrust < 0.1) return true;

    Vector3D currentDir;
    switch (bestDir)
    {
        case "Up":       currentDir = _controller.WorldMatrix.Up; break;
        case "Down":     currentDir = -_controller.WorldMatrix.Up; break;
        case "Right":    currentDir = _controller.WorldMatrix.Right; break;
        case "Left":     currentDir = -_controller.WorldMatrix.Right; break;
        case "Forward":  currentDir = _controller.WorldMatrix.Forward; break;
        case "Backward": currentDir = -_controller.WorldMatrix.Forward; break;
        default:         return true;
    }
    currentDir.Normalize();

    Vector3D targetDir = -downDir;
    targetDir.Normalize();

    double alignDot = (
		MathHelper.Clamp(Vector3D.Dot(currentDir, targetDir), -1.0, 1.0)
	);

    double rotSpeed = _controller.GetShipVelocities().AngularVelocity.Length();
    const double ROT_EPS = 0.01;      // рад/с

    return alignDot > ALIGN_EPS && rotSpeed < ROT_EPS;
}


void ReleaseGyros()
{
    foreach (var gyro in _gyros)
    {
        gyro.GyroOverride = false;
        gyro.Pitch = 0;
        gyro.Yaw = 0;
        gyro.Roll = 0;
    }
}


void GetCamerasInDirection(List<IMyCameraBlock> allCameras, List<IMyCameraBlock> availableCameras, Vector3D direction)
{
    availableCameras.Clear();
    foreach (var c in allCameras)
    {
        if (c == null || c.Closed || !c.IsWorking || !c.EnableRaycast) continue;
        if (TestCameraAngles(c, direction))
            availableCameras.Add(c);
    }
}

bool TestCameraAngles(IMyCameraBlock camera, Vector3D direction)
{
    Vector3D local = Vector3D.Rotate(direction, MatrixD.Transpose(camera.WorldMatrix));
    
    if (local.Z > 0) return false;
    
    var yawTan = Math.Abs(local.X / local.Z);
    var localSq = local * local;
    var pitchTanSq = localSq.Y / (localSq.X + localSq.Z);
    
    return yawTan <= 1 && pitchTanSq <= 1;
}

void CapturePlanetData(double grav)
{
    if (_planetDataReady) return;
    if (grav < 0.1) return;

    if (_rc == null || !_rc.TryGetPlanetPosition(out _planetCenter))
        return;

    Vector3D downDir = Vector3D.Normalize(_currentGravity);
    double rayDist = Math.Max(_currentHeight + 500, 1000);

    var downCameras = new List<IMyCameraBlock>();
    GetCamerasInDirection(_fsCameras, downCameras, downDir);

    if (downCameras.Count == 0)
    {
        Echo("CAPTURE: no camera looking down");
        return;
    }

    foreach (var cam in downCameras)
    {
        if (cam.AvailableScanRange < rayDist)
        {
            Echo($"CAPTURE {cam.CustomName}: not enough charge ({cam.AvailableScanRange:F0}/{rayDist:F0})");
            continue;
        }

        Vector3D localDir = Vector3D.Rotate(downDir, MatrixD.Transpose(cam.WorldMatrix));

        float pitch = (float)(Math.Atan2(localDir.Y, -localDir.Z) * 180.0 / Math.PI);
        float yaw   = (float)(Math.Atan2(localDir.X, -localDir.Z) * 180.0 / Math.PI);

        MyDetectedEntityInfo hit = cam.Raycast(rayDist, pitch, yaw);

        if (hit.IsEmpty() || !hit.HitPosition.HasValue)
        {
            Echo($"CAPTURE {cam.CustomName}: miss (pitch={pitch:F1}, yaw={yaw:F1})");
            continue;
        }
        _surfacePoint = hit.HitPosition.Value;
        _planetRadius = Vector3D.Distance(_planetCenter, _surfacePoint);
        _planetDataReady = true;

        Echo($"PLANET DATA via {cam.CustomName}: R={_planetRadius:F0} m, Type={hit.Type}");
        Echo($"Center = {_planetCenter}");
        Echo($"Surface = {_surfacePoint}");
        return;
    }

    Echo("CAPTURE: no camera hit planet, retry next tick");
}



double CalculateMinSafeHeight()
{
    if (!_planetDataReady || _planetRadius < 1)
        return -1;

    RefreshPlanetCache();
    if (_cachedRsea < 1) return -1;

    double R_sea = _cachedRsea;
    double maxR = R_sea * 1.12;
    double shipR = Vector3D.Distance(_controller.GetPosition(), _planetCenter);
    double currentSeaLevelHeight = shipR - R_sea;

    string[] sides = { "U", "D", "L", "R", "F", "B" };
    double bestTWR = 0;
    double g_surface_real = PredictGravity(0);

    foreach (var side in sides)
    {
        double twr = GetTWR(g_surface_real, side, false);
        if (twr > bestTWR) bestTWR = twr;
    }

    if (bestTWR <= 0) return -1;

    double a_max = bestTWR * g_surface_real;
    double minSafeHeight = currentSeaLevelHeight;

    double b = _currentGravity.Length();
    if (shipR > maxR)
        b = _currentGravity.Length() * Math.Pow(shipR / maxR, 7.0);

    for (double h = currentSeaLevelHeight; h >= 0; h -= 10.0)
    {
        double r = h + R_sea;
        double gAtH;
        if (r <= maxR)
            gAtH = _cachedG0;
        else
            gAtH = b * Math.Pow(maxR / r, 7.0);

        if (gAtH > a_max)
            break;

        minSafeHeight = h;
    }

    return Math.Round(minSafeHeight / 40.0) * 40.0;
}


double PredictGravity(double heightAboveSurface)
{
    if (!_planetDataReady || _planetRadius < 1)
        return _currentGravity.Length();

    RefreshPlanetCache();

    if (_cachedRsea < 1 || _cachedG0 < 0.01)
        return _currentGravity.Length();

    double maxR = _cachedRsea * 1.12;
    double r = _cachedRsea + heightAboveSurface;

    if (r <= maxR)
        return _cachedG0;

    return _cachedG0 * Math.Pow(maxR / r, 7.0);
}





double GetMinSafeHeightCached()
{
    _cachedMinSafeHTimer += Runtime.TimeSinceLastRun.TotalSeconds;
    if (_cachedMinSafeHTimer >= MIN_SAFE_H_REFRESH || _cachedMinSafeH < 0)
    {
        _cachedMinSafeH = CalculateMinSafeHeight();
        _cachedMinSafeHTimer = 0;
    }
    return _cachedMinSafeH;
}


double CalculateStopDistanceReal(double v, double h0, double aT)
{
    if (v <= 0.01) return 0;
    if (aT <= 0.01) return double.PositiveInfinity;
    if (!_planetDataReady || _planetRadius < 1) return (v*v)/(2*aT);

    RefreshPlanetCache();
    if (_cachedRsea < 1) return (v*v)/(2*aT);

    double g0 = _cachedG0;
    double eR = _cachedRsea;
    double mR = eR * 1.12;
    double mH = mR - eR;
    double K = g0 * Math.Pow(mR, 7.0) / 6.0;

    double lo = Math.Max(-eR + 1, h0 - 1e6);
    double hi = h0;

    for (int iter = 0; iter < 40; iter++)
    {
        double h = 0.5 * (lo + hi);
        double gWork = 0;

        double pHi = Math.Min(h0, mH);
        double pLo = Math.Min(h, mH);
        if (pHi > pLo) gWork += g0 * (pHi - pLo);

        double tHi = h0;
        double tLo = Math.Max(h, mH);
        if (tHi > tLo)
        {
			gWork += K * (1.0 / Math.Pow(eR + tLo, 6.0) - 1.0 / Math.Pow(eR + tHi, 6.0));
        }

        double res = 0.5 * v * v + gWork - aT * (h0 - h);

        if (res > 0) hi = h;
        else lo = h;
    }

    return h0 - lo;
}




bool InvertedShip()
{
	if (_currentGravity.LengthSquared() < 0.01) return false;
	Vector3D shipUp = _controller.WorldMatrix.Up;
	Vector3D upWorld = -Vector3D.Normalize(_currentGravity);
	return Vector3D.Dot(shipUp, upWorld) < 0;
}

double GetThrustUpNow()
{
    if (_controller == null || _currentGravity.LengthSquared() < 0.01) return 0;
    Vector3D upWorld = Vector3D.Normalize(_currentGravity);
    double now = 0;
    foreach (var t in _thrusters)
    {
        if (!t.IsWorking) continue;
        double dot = Vector3D.Dot(ThrustDir(t), upWorld);
        if (dot > 0.3) now += t.MaxEffectiveThrust * dot;
    }
    return now;
}



void RefreshPlanetCache()
{
    _planetCacheTimer += Runtime.TimeSinceLastRun.TotalSeconds;
    if (_planetCacheTimer < PLANET_CACHE_REFRESH && _cachedRsea > 1 && _cachedG0 > 0.01)
        return;

    _planetCacheTimer = 0;

    double shipR = Vector3D.Distance(_controller.GetPosition(), _planetCenter);
    double seaLevelHeight;
    if (!_controller.TryGetPlanetElevation(MyPlanetElevation.Sealevel, out seaLevelHeight))
        return;

    double R_sea = shipR - seaLevelHeight;
    if (R_sea < 1) return;

    double maxR = R_sea * 1.12;
    double g_current = _currentGravity.Length();

    double g0;
    if (shipR <= maxR)
        g0 = g_current;                               
    else
        g0 = g_current * Math.Pow(shipR / maxR, 7.0);

    if (_cachedRsea < 1)
    {
        _cachedRsea = R_sea;
        _cachedG0 = g0;
    }
    else
    {
        _cachedRsea = _cachedRsea * 0.95 + R_sea * 0.05;
        _cachedG0   = _cachedG0   * 0.95 + g0   * 0.05;
    }
}




#region Thruster Direction Container
public class ThrustDirectionCalculator
{
    public List<IMyThrust> ThrusterList
    {
        private get { return _thrusterList; }
        set
        {
            _thrusterList = value;
            UpdateThrustDirectionSums();
        }
    }
    List<IMyThrust> _thrusterList = null;

    public IMyCubeGrid ReferenceGrid
    {
        get { return _referenceGrid; }
        set
        {
            if (value != _referenceGrid)
            {
                _referenceGrid = value;
                UpdateThrustDirectionSums();
            }
        }
    }
    IMyCubeGrid _referenceGrid = null;

    Vector3D[] _directions = new Vector3D[6]
    {
        Vector3D.Right,
        Vector3D.Left,
        Vector3D.Up,
        Vector3D.Down,
        Vector3D.Backward,
        Vector3D.Forward,
    };

    public double[] _thrustSums = new double[6];

    public ThrustDirectionCalculator(IMyCubeGrid referenceGrid, List<IMyThrust> thrusters)
    {
        ThrusterList = thrusters;
        ReferenceGrid = referenceGrid;
    }

    void UpdateThrustDirectionSums()
    {
        if (_referenceGrid == null) return;

        for (int i = 0; i < _thrustSums.Length; ++i)
            _thrustSums[i] = 0;

        MatrixD transposedWm = MatrixD.Transpose(ReferenceGrid.WorldMatrix);
        foreach (var thrust in ThrusterList)
        {
            Vector3D dirn = Vector3D.Rotate(ThrustDir(thrust) * thrust.MaxEffectiveThrust, transposedWm);
            if (dirn.X >= 0) _thrustSums[0] += dirn.X; else _thrustSums[1] -= dirn.X;
            if (dirn.Y >= 0) _thrustSums[2] += dirn.Y; else _thrustSums[3] -= dirn.Y;
            if (dirn.Z >= 0) _thrustSums[4] += dirn.Z; else _thrustSums[5] -= dirn.Z;
        }
    }

    public Vector3D GetThrustInDirection(Vector3D worldDirection)
    {
        MatrixD transposedWm = MatrixD.Transpose(ReferenceGrid.WorldMatrix);
        Vector3D localDirection = Vector3D.Rotate(worldDirection, transposedWm);
        Vector3D thrustSum = Vector3D.Zero;

        for (int i = 0; i < 6; ++i)
        {
            var thrustDirn = _directions[i] * _thrustSums[i];
            double dot = 0;
            Vector3D.Dot(ref thrustDirn, ref localDirection, out dot);
            if (dot > 0)
                thrustSum += thrustDirn;
        }

        return Vector3D.Rotate(thrustSum, _referenceGrid.WorldMatrix);
    }
}
#region Gravity Field
double CalculateGravityFieldHeight()
{
    if (!_planetDataReady) return -1;

    double seaLevelHeight;
    if (!_controller.TryGetPlanetElevation(MyPlanetElevation.Sealevel, out seaLevelHeight))
        return -1;

    double maxHeight = 0;
    for (double h = seaLevelHeight; h < 1e6; h += 1000.0)
    {
        double g = PredictGravity(h);
        if (g < 0.5) break;
        maxHeight = h;
    }
    return maxHeight;
}


#endregion
#endregion

class Operation_Bar
{
    static public Program thisprog;
    static string[] FUNCTION_BAR = new string[] 
    { 
        "", 
        " ===||===", 
        " ==|==|==", 
        " =|====|=", 
        " |======|", 
        "  ====== " 
    };
    static int FUNCTION_TIMER = 4;
    static string Thistitle;
    static string ThisVersion;

    public Operation_Bar(Program ThisProgram_, string Thistitle_, string ThisVersion_)
    {
        thisprog = ThisProgram_;
        Thistitle = Thistitle_;
        ThisVersion = ThisVersion_;
    }

    static public void DisplayBar()
    {
        FUNCTION_TIMER++;
        thisprog.Echo("         ~"  + Thistitle + "~  \n               " + FUNCTION_BAR[FUNCTION_TIMER] + "");
        thisprog.Echo("         Version: " + ThisVersion + "\n");
        if (FUNCTION_TIMER == 5) { FUNCTION_TIMER = 0; }
    }
}