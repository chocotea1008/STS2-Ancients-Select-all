![Ancients-Select-all 미리보기](assets/preview.webp)

# Ancients-Select-all

[English](README.md)

지원되는 고대의 존재 이벤트에서 현재 조건상 가능한 유물 선택지를 전부 보여주고, 그 목록을 기존 3칸 크기 UI 안에서만 스크롤되게 만드는 Slay the Spire 2 모드입니다.

[Download](https://github.com/chocotea1008/STS2-Ancients-Select-All/releases)

## 기능

- 원래 3개만 보이던 유물 선택지를 가능한 전체 목록으로 확장합니다.
- 스크롤은 기존 고대 선택 박스 안에서만 동작합니다.
- 고대의 존재별 `json` 설정을 지원합니다.
- `AdditionalEnabledAncients`를 통해 업데이트되거나 모드로 추가된 고대의 존재도 범용 호환 경로로 대응합니다.

## 기본 지원 고대의 존재

- `Neow`
- `Pael`
- `Tanx`
- `Vakuu`
- `Darv`
- `Orobas`
- `Tezcatara`
- `Nonupeipe`

## 빌드 버전 설치

1. `release/ancient_all_relics_scroll/` 폴더 안의 파일들을 `Slay the Spire 2/mods/ancient_all_relics_scroll/`에 넣습니다.
2. 최종 경로가 `Slay the Spire 2/mods/ancient_all_relics_scroll/` 형태가 되면 됩니다.
3. 모드 로딩을 켜고 게임을 실행합니다.

`release/ancient_all_relics_scroll.zip`을 풀어서 설치해도 됩니다.

## 설정 방법

모드 폴더 안의 `ancient_all_relics_scroll.config.json`을 수정하면 됩니다.

기본값:

- `Neow`만 `true`
- 나머지 기본 고대의 존재는 모두 `false`

예시:

```json
{
  "Neow": true,
  "Pael": false,
  "Tanx": false,
  "Vakuu": false,
  "Darv": false,
  "Orobas": false,
  "Tezcatara": false,
  "Nonupeipe": false,
  "AdditionalEnabledAncients": []
}
```

`AdditionalEnabledAncients`에는 고대 이벤트의 id 또는 클래스명을 넣을 수 있습니다.

호환성을 위해 내부 모드 id와 파일명은 `ancient_all_relics_scroll`을 그대로 사용합니다.

## 소스 빌드

1. 이 저장소를 `Slay the Spire 2/_mod_sources/STS2-Ancients-Select-All` 경로에 클론합니다.
2. `dotnet build STS2-Ancients-Select-All.csproj -c Release`를 실행합니다.
3. 빌드가 끝나면 dll, manifest, config가 `Slay the Spire 2/mods/ancient_all_relics_scroll`로 복사됩니다.

소스 네임스페이스는 `AncientsSelectAll`입니다.

## 참고

- 범용 호환은 해당 고대가 게임의 기본 `AllPossibleOptions`와 잠금 상태 처리 패턴을 따를수록 잘 맞습니다.
- 오픈소스 프로젝트는 저장소 루트에 포함되어 있습니다.
- 바로 설치 가능한 빌드본은 `release/` 폴더에 포함되어 있습니다.
