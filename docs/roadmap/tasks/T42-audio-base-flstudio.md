---
id: T42
title: Audio base (FL Studio + AudioManager)
milestone: M6 Vertical slice
status: Por hacer
priority: Media
area: Audio
estimate_hours: 4
actual_hours: 0
due_date: 2027-05-30
depends_on: [T28]
github_issue: 42
---
## Objetivo
Dar vida y retroalimentación sensorial al vertical slice integrando un `AudioManager` reutilizable, música ambiental mínima y SFX esenciales producidos en FL Studio (GDD págs. 6, 14).

## Entregable
- `AudioManager` persistente con canales separados (`Music`, `SFX`) y control de volumen.
- Al menos 1 pista ambiental (base/exploración) y 5–6 SFX básicos (clic UI, construir, tick/recurso, ataque, golpe/fallo, fin de turno).

## Guía paso a paso en Unity
1. Exportar audio desde FL Studio: `.ogg` para música ambiental, `.wav` cortos para SFX en `Assets/_Project/Audio/`.
2. En **Inspector** de clips de música: marcar `Load Type: Streaming` y `Preload Audio Data` según necesidad; en SFX: `Decompress On Load`.
3. Crear prefab `PF_AudioManager` con dos `AudioSource` (`musicSource` en loop, `sfxSource` sin loop) y script `AudioManager.cs`.
4. Añadir `AudioMixer` (`Create → Audio → Audio Mixer`) con grupos `Master`, `Music`, `SFX` para conectar al menú de pausa (`T31`).
5. Disparar SFX desde botones UI, `BuildingPlacer`, `CombatController` y `EventModalUI`.

## Ejemplo / Referencia
```csharp
public void PlaySfx(AudioClip clip, float pitchVariance = 0.05f)
{
    if (clip == null) return;
    sfxSource.pitch = 1f + UnityEngine.Random.Range(-pitchVariance, pitchVariance);
    sfxSource.PlayOneShot(clip);
}
```

## Criterio de listo
- [ ] Existe música ambiental en loop sin cortes audibles.
- [ ] Acciones clave de UI, base y combate tienen SFX claro.
- [ ] El volumen de música y SFX se puede ajustar desde el menú de pausa (`T31`).

## Notas
Nueva tarea agregada para cubrir la sección de sonido del GDD (`FL Studio`).
