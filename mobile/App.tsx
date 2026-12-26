import { StatusBar } from 'expo-status-bar';
import { useEffect, useMemo, useRef, useState } from 'react';
import {
  ActivityIndicator,
  KeyboardAvoidingView,
  Platform,
  Pressable,
  SafeAreaView,
  ScrollView,
  StyleSheet,
  Text,
  TextInput,
  View,
} from 'react-native';
import { checkLetter, startRound } from './src/api';
import { defaultApiUrl } from './src/config';
import { formatDate, formatNumber } from './src/format';
import { GameRound, LetterBox } from './src/types';

type Screen = 'home' | 'loading' | 'game';

function emptyBoxes(wordLengths: number[]): LetterBox[] {
  const count = wordLengths.reduce((sum, length) => sum + length, 0);
  return Array.from({ length: count }, () => ({ value: '', state: 'empty' }));
}

function firstLetter(value: string) {
  const match = value.match(/[0-9A-Za-zÀ-ÿĞÜŞİÖÇğüşıöç]/);
  return match ? match[0] : '';
}

export default function App() {
  const apiUrl = defaultApiUrl();
  const inputRef = useRef<any>(null);
  const [screen, setScreen] = useState<Screen>('home');
  const [round, setRound] = useState<GameRound | null>(null);
  const [boxes, setBoxes] = useState<LetterBox[]>([]);
  const [cursor, setCursor] = useState(0);
  const [playerName, setPlayerName] = useState<string | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [checking, setChecking] = useState(false);

  const solved = Boolean(playerName);

  const totals = useMemo(() => {
    if (!round) {
      return { appearances: 0, goals: 0 };
    }

    return round.clubStats.reduce(
      (sum, item) => ({
        appearances: sum.appearances + item.appearances,
        goals: sum.goals + item.goals,
      }),
      { appearances: 0, goals: 0 },
    );
  }, [round]);

  useEffect(() => {
    if (Platform.OS !== 'web' || screen !== 'game' || solved) {
      return;
    }

    function onKeyDown(event: KeyboardEvent) {
      if (event.key.length === 1) {
        void onType(event.key);
      }
    }

    window.addEventListener('keydown', onKeyDown);
    return () => window.removeEventListener('keydown', onKeyDown);
  }, [screen, solved, cursor, checking, round]);

  async function beginRound() {
    setScreen('loading');
    setError(null);
    setPlayerName(null);
    setCursor(0);

    try {
      const nextRound = await startRound(apiUrl);
      setRound(nextRound);
      setBoxes(emptyBoxes(nextRound.wordLengths ?? []));
      setScreen('game');
    } catch (err) {
      setRound(null);
      setBoxes([]);
      setScreen('home');
      setError(err instanceof Error ? err.message : 'Tur başlatılamadı.');
    }
  }

  async function onType(raw: string) {
    if (!round || solved || checking) {
      return;
    }

    const letter = firstLetter(raw);
    if (!letter) {
      return;
    }

    setChecking(true);
    setError(null);

    try {
      const result = await checkLetter(apiUrl, round.roundId, cursor, letter);
      setBoxes((current) =>
        current.map((box, index) =>
          index === cursor
            ? { value: letter.toUpperCase(), state: result.correct ? 'correct' : 'wrong' }
            : box,
        ),
      );

      if (result.correct) {
        if (result.completed) {
          setPlayerName(result.playerName ?? 'Doğru');
        } else {
          setCursor((value) => value + 1);
        }
      }
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Harf kontrol edilemedi.');
    } finally {
      setChecking(false);
    }
  }

  return (
    <SafeAreaView style={styles.safe}>
      <StatusBar style="light" />
      <KeyboardAvoidingView
        style={styles.flex}
        behavior={Platform.OS === 'ios' ? 'padding' : undefined}
      >
        {screen === 'home' && (
          <View style={styles.home}>
            <Text style={styles.brand}>WhoPlayed</Text>
            <Text style={styles.title}>Bu futbolcu kim?</Text>
            <Text style={styles.lead}>Takımlara bak, ismi harf harf yaz.</Text>
            {error ? <Text style={styles.error}>{error}</Text> : null}
            <Pressable style={styles.button} onPress={beginRound}>
              <Text style={styles.buttonText}>Başla</Text>
            </Pressable>
          </View>
        )}

        {screen === 'loading' && (
          <View style={styles.center}>
            <ActivityIndicator size="large" color="#E8F5A8" />
          </View>
        )}

        {screen === 'game' && round && (
          <View style={styles.flex}>
            <ScrollView contentContainerStyle={styles.gameContent}>
              <View style={styles.topRow}>
                <Pressable onPress={() => setScreen('home')}>
                  <Text style={styles.back}>Geri</Text>
                </Pressable>
                <Text style={styles.meta}>
                  {formatNumber(totals.appearances)} maç · {formatNumber(totals.goals)} gol
                </Text>
              </View>

              {round.clubs.map((club) => {
                const stat = round.clubStats.find((item) => item.clubName === club.clubName);
                return (
                  <View key={`${club.clubName}-${club.joined}`} style={styles.row}>
                    <View style={styles.rowMain}>
                      <Text style={styles.club}>{club.clubName}</Text>
                      <Text style={styles.dates}>
                        {formatDate(club.joined)} — {formatDate(club.left)}
                      </Text>
                    </View>
                    {stat ? (
                      <Text style={styles.stat}>
                        {stat.appearances} maç · {stat.goals} gol
                      </Text>
                    ) : null}
                  </View>
                );
              })}
            </ScrollView>

            <View style={styles.guessBar}>
              {solved ? (
                <Text style={styles.success}>{playerName}</Text>
              ) : (
                <Text style={styles.hint}>Harfe bas. Doğruysa yeşil, yanlışsa kırmızı.</Text>
              )}

              <Pressable
                style={styles.boxesWrap}
                onPress={() => inputRef.current?.focus()}
              >
                {renderBoxes(round.wordLengths, boxes, cursor, solved)}
              </Pressable>

              {!solved && Platform.OS !== 'web' ? (
                <TextInput
                  ref={inputRef}
                  value=""
                  onChangeText={onType}
                  autoCapitalize="characters"
                  autoCorrect={false}
                  autoFocus
                  caretHidden
                  showSoftInputOnFocus
                  style={styles.nativeInput}
                />
              ) : null}

              {solved ? (
                <Pressable style={styles.button} onPress={beginRound}>
                  <Text style={styles.buttonText}>Yeni tur</Text>
                </Pressable>
              ) : null}

              {error ? <Text style={styles.error}>{error}</Text> : null}
            </View>
          </View>
        )}
      </KeyboardAvoidingView>
    </SafeAreaView>
  );
}

function renderBoxes(
  wordLengths: number[],
  boxes: LetterBox[],
  cursor: number,
  solved: boolean,
) {
  let offset = 0;

  return (
    <View style={styles.words}>
      {wordLengths.map((length, wordIndex) => {
        const start = offset;
        offset += length;

        return (
          <View key={`word-${wordIndex}`} style={styles.word}>
            {Array.from({ length }, (_, letterIndex) => {
              const index = start + letterIndex;
              const box = boxes[index] ?? { value: '', state: 'empty' };
              const active = !solved && index === cursor;

              return (
                <View
                  key={`letter-${index}`}
                  style={[
                    styles.box,
                    box.state === 'correct' && styles.boxCorrect,
                    box.state === 'wrong' && styles.boxWrong,
                    active && styles.boxActive,
                  ]}
                >
                  <Text
                    style={[
                      styles.boxText,
                      box.state === 'correct' && styles.boxTextCorrect,
                      box.state === 'wrong' && styles.boxTextWrong,
                    ]}
                  >
                    {box.value}
                  </Text>
                </View>
              );
            })}
          </View>
        );
      })}
    </View>
  );
}

const styles = StyleSheet.create({
  safe: {
    flex: 1,
    backgroundColor: '#101412',
  },
  flex: {
    flex: 1,
  },
  home: {
    flex: 1,
    padding: 28,
    justifyContent: 'center',
  },
  center: {
    flex: 1,
    alignItems: 'center',
    justifyContent: 'center',
  },
  brand: {
    color: '#E8F5A8',
    fontSize: 13,
    fontWeight: '700',
    letterSpacing: 1.4,
    marginBottom: 10,
  },
  title: {
    color: '#F4F7F2',
    fontSize: 32,
    fontWeight: '800',
    marginBottom: 10,
  },
  lead: {
    color: '#B7C4BC',
    fontSize: 16,
    marginBottom: 28,
  },
  button: {
    backgroundColor: '#E8F5A8',
    borderRadius: 12,
    paddingVertical: 14,
    alignItems: 'center',
  },
  buttonText: {
    color: '#142016',
    fontSize: 16,
    fontWeight: '800',
  },
  gameContent: {
    paddingHorizontal: 20,
    paddingTop: 16,
    paddingBottom: 20,
  },
  topRow: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    alignItems: 'center',
    marginBottom: 18,
  },
  back: {
    color: '#B7C4BC',
    fontSize: 15,
  },
  meta: {
    color: '#E8F5A8',
    fontSize: 14,
    fontWeight: '700',
  },
  row: {
    paddingVertical: 12,
    borderBottomWidth: StyleSheet.hairlineWidth,
    borderBottomColor: '#2A332E',
    flexDirection: 'row',
    justifyContent: 'space-between',
    gap: 12,
  },
  rowMain: {
    flex: 1,
  },
  club: {
    color: '#F4F7F2',
    fontSize: 16,
    fontWeight: '700',
  },
  dates: {
    color: '#8FA198',
    marginTop: 4,
    fontSize: 13,
  },
  stat: {
    color: '#C9D5CE',
    fontSize: 13,
    marginTop: 2,
  },
  guessBar: {
    paddingHorizontal: 16,
    paddingTop: 14,
    paddingBottom: 18,
    borderTopWidth: StyleSheet.hairlineWidth,
    borderTopColor: '#2A332E',
    backgroundColor: '#141A17',
  },
  hint: {
    color: '#8FA198',
    textAlign: 'center',
    marginBottom: 12,
    fontSize: 13,
  },
  success: {
    color: '#E8F5A8',
    textAlign: 'center',
    fontSize: 20,
    fontWeight: '800',
    marginBottom: 12,
  },
  boxesWrap: {
    marginBottom: 8,
  },
  words: {
    flexDirection: 'row',
    flexWrap: 'wrap',
    justifyContent: 'center',
    gap: 14,
  },
  word: {
    flexDirection: 'row',
    gap: 6,
  },
  box: {
    width: 34,
    height: 42,
    borderRadius: 8,
    borderWidth: 1.5,
    borderColor: '#3A4740',
    backgroundColor: '#1B221E',
    alignItems: 'center',
    justifyContent: 'center',
  },
  boxActive: {
    borderColor: '#E8F5A8',
  },
  boxCorrect: {
    backgroundColor: '#1F7A45',
    borderColor: '#2FBF6B',
  },
  boxWrong: {
    backgroundColor: '#8E2F2A',
    borderColor: '#E15A52',
  },
  boxText: {
    color: '#F4F7F2',
    fontSize: 18,
    fontWeight: '800',
  },
  boxTextCorrect: {
    color: '#F4FFF7',
  },
  boxTextWrong: {
    color: '#FFE8E6',
  },
  nativeInput: {
    position: 'absolute',
    left: 16,
    right: 16,
    top: 36,
    height: 48,
    opacity: 0.02,
  },
  error: {
    color: '#FF8A7A',
    textAlign: 'center',
    marginTop: 10,
  },
});
