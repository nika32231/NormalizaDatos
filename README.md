# NormalizaDatos

Este repositorio contiene ejercicios sobre normalización de datos en C# (.NET 8.0).

## Proyectos

- **Ejercicio_1**: Normalización de datos sin LINQ
- **Ejercicio_2**: Normalización de datos con LINQ (sintaxis de método)
- **Ejercicio_3**: Normalización de datos con LINQ (sintaxis tipo SQL)

## Cómo cerrar el puerto 3306 (MySQL)

El puerto 3306 es el puerto predeterminado utilizado por MySQL/MariaDB. Si necesitas cerrar este puerto, aquí hay varias formas de hacerlo según tu sistema operativo:

### Windows

#### Método 1: Detener el servicio MySQL
1. Abrir el Panel de Control de Servicios:
   - Presiona `Win + R`
   - Escribe `services.msc` y presiona Enter
2. Busca el servicio "MySQL" o "MySQL80" (el nombre puede variar)
3. Haz clic derecho sobre el servicio y selecciona "Detener"

#### Método 2: Usando la línea de comandos (como Administrador)
```cmd
net stop MySQL
```
o
```cmd
net stop MySQL80
```

#### Método 3: Usando PowerShell (como Administrador)
```powershell
Stop-Service -Name MySQL
```

### Linux (Ubuntu/Debian)

#### Método 1: Detener el servicio MySQL
```bash
sudo systemctl stop mysql
```
o para MariaDB:
```bash
sudo systemctl stop mariadb
```

#### Método 2: Deshabilitar el inicio automático
```bash
sudo systemctl disable mysql
sudo systemctl stop mysql
```

#### Método 3: Desinstalar MySQL (opcional)
```bash
sudo apt-get remove mysql-server
sudo apt-get purge mysql-server
```

### Linux (CentOS/RHEL/Fedora)

```bash
sudo systemctl stop mysqld
```
o
```bash
sudo systemctl disable mysqld
sudo systemctl stop mysqld
```

### macOS

#### Método 1: Usando Homebrew
```bash
brew services stop mysql
```

#### Método 2: Usando el comando mysql
```bash
sudo /usr/local/mysql/support-files/mysql.server stop
```

### Verificar que el puerto esté cerrado

#### Windows
```cmd
netstat -ano | findstr :3306
```

#### Linux/macOS
```bash
sudo lsof -i :3306
```
o
```bash
netstat -tuln | grep 3306
```

Si no se muestra ninguna salida, el puerto 3306 está cerrado.

### Alternativas

Si solo necesitas que MySQL no use el puerto 3306 pero quieres mantenerlo funcionando:

1. **Cambiar el puerto de MySQL**: Edita el archivo de configuración de MySQL (my.cnf o my.ini) y cambia la línea:
   ```ini
   port=3306
   ```
   a otro puerto, por ejemplo:
   ```ini
   port=3307
   ```

2. **Usar un firewall**: Bloquea el acceso al puerto 3306 usando las reglas del firewall de tu sistema operativo.

#### Firewall en Windows
```cmd
netsh advfirewall firewall add rule name="Block MySQL Port" dir=in action=block protocol=TCP localport=3306
```

#### Firewall en Linux (UFW)
```bash
sudo ufw deny 3306/tcp
```

#### Firewall en Linux (iptables)
```bash
sudo iptables -A INPUT -p tcp --dport 3306 -j DROP
```

## Requisitos

- .NET 8.0 SDK

## Compilación y Ejecución

```bash
# Compilar todos los proyectos
dotnet build

# Ejecutar Ejercicio_1
dotnet run --project Ejercicio_1

# Ejecutar Ejercicio_2
dotnet run --project Ejercicio_2

# Ejecutar Ejercicio_3
dotnet run --project Ejercicio_3
```

## Notas

Este repositorio no incluye ninguna conexión a bases de datos MySQL. Los ejercicios trabajan con datos en memoria para demostrar técnicas de normalización.
