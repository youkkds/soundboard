# Editor de Audio - Soundboard Pro

## Descripción

El editor integrado permite editar archivos de audio de manera profesional sin necesidad de software externo.

## Operaciones Disponibles

### 1. **Recortar (Trim)**
Mantiene solo la sección seleccionada del audio, descarta el resto.

```
Antes:  |=====•OOOOOOOO•=====|
Después:       |OOOOOOOO|
```

### 2. **Cortar (Cut)**
Extrae una sección del audio a un nuevo archivo.

```
Antes:  |=====•OOOOOOOO•=====|
Después:       |OOOOOOOO| → nuevo_archivo.wav
```

### 3. **Normalizar Volumen**
Ajusta automáticamente el volumen al máximo sin distorsión.

### 4. **Fade In**
Añade entrada suave al principio del audio (0% → 100% en X segundos)

### 5. **Fade Out**
Añade salida suave al final del audio (100% → 0% en X segundos)

### 6. **Convertir Formato**
Cambia el formato del archivo (MP3, WAV, OGG, etc.)

## Cómo Usar

### Paso 1: Cargar Archivo
1. Haz clic en "Cargar Audio"
2. Selecciona un archivo de audio
3. Se mostrará la forma de onda

### Paso 2: Seleccionar Sección
- Ingresa los tiempos en segundos
- O arrastra los marcadores en la forma de onda
- El indicador muestra la duración seleccionada

### Paso 3: Elegir Operación
- **Mantener**: Guarda sin cambios
- **Recortar**: Mantiene solo la sección
- **Cortar**: Crea nuevo archivo con la sección

### Paso 4: Aplicar
1. Haz clic en "Aplicar Edición"
2. Espera a que se procese
3. Se guardará el archivo editado

## Atajos de Teclado

| Tecla | Acción |
|-------|--------|
| Espacio | Reproducir/Pausar vista previa |
| S | Ir a inicio |
| E | Ir a fin |
| Ctrl+Z | Deshacer |
| Escape | Cancelar |

## Ejemplos Prácticos

### Eliminar Intro y Outro
1. Carga la canción
2. Identifica dónde comienza la parte principal (ej: 5s)
3. Identifica dónde termina (ej: 190s)
4. Selecciona Recortar
5. Ingresa: Inicio=5s, Fin=190s
6. Aplica cambios

### Extraer Efecto de Sonido
1. Carga el archivo con múltiples efectos
2. Localiza el efecto en la forma de onda
3. Selecciona Cortar
4. Ingresa los tiempos del efecto
5. Se creará un nuevo archivo solo con ese efecto

## Consejos

- Los archivos originales se conservan siempre
- Los archivos editados se guardan con sufijo "_editado"
- Puedes hacer múltiples ediciones del mismo archivo
- La normalización mejora la consistencia de volumen
- Usa fade in/out para transiciones suaves

## Limitaciones

- Máximo fade: 30 segundos
- Archivos >500MB pueden ser lentos
- Se preservan los metadatos originales
