// Ders adını, her ekranda aynı kalan bir yay rengiyle gösterir.
const tones = ['blue', 'red', 'yellow', 'ink'];

export function lessonTone(name) {
  let total = 0;
  for (const letter of name) total = (total * 2 + letter.codePointAt(0)) % 9973;
  return tones[total % tones.length];
}
export default function LessonTag({ name }) {
  return <span className={`lesson-tag tone-${lessonTone(name)}`}>{name}</span>;
}
