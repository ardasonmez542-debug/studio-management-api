// Ana sayfadaki reformer aletini çizer; yalnızca süslemedir.
const coil = (y) => `M112 ${y}${' q5 -13 10 0 q5 13 10 0'.repeat(8)}`;

export default function ReformerArt() {
  return <svg className="reformer" viewBox="0 0 680 330" fill="none" aria-hidden="true">
    <ellipse cx="350" cy="304" rx="320" ry="13" fill="#152c8c" />
    <circle cx="590" cy="112" r="66" fill="#ffcf33" /><path d="M637 66a66 66 0 0 1-93 93 66 66 0 0 0 93-93Z" fill="#eeb400" />
    <path d="M62 246h28v56H62zM318 246h28v56h-28zM606 246h28v56h-28z" fill="#b9824b" />
    <path d="M62 246h10v56H62zM318 246h10v56h-10zM606 246h10v56h-10z" fill="#d9a56c" />
    <path d="M66 226V92q0-14 14-14h48" stroke="#eef1ff" strokeWidth="10" strokeLinecap="round" />
    <path d="M100 78h44" stroke="#14182b" strokeWidth="20" strokeLinecap="round" />
    <path d={coil(186)} stroke="#e23b2e" strokeWidth="5" strokeLinecap="round" />
    <path d={coil(206)} stroke="#ffcf33" strokeWidth="5" strokeLinecap="round" />
    <path d="M44 218h604v32H44z" fill="#d9a56c" /><path d="M44 240h604v10H44z" fill="#b9824b" /><path d="M44 218h604v4H44z" fill="#f0c794" />
    <circle cx="300" cy="212" r="8" fill="#14182b" /><circle cx="500" cy="212" r="8" fill="#14182b" />
    <path d="M270 190h262v14H270z" fill="#eef1ff" />
    <rect x="266" y="162" width="270" height="30" rx="10" fill="#e23b2e" /><path d="M266 180h270v2q0 10-10 10H276q-10 0-10-10Z" fill="#b92a20" />
    <path d="M462 162v-24q0-12 12-12h8q12 0 12 12v24Z" fill="#14182b" />
    <path d="M500 150h28l10-20q3-8-6-8h-22q-10 0-10 10Z" fill="#c93226" />
    <path d="M530 170 Q590 150 628 178" stroke="#eef1ff" strokeWidth="4" /><path d="M628 220v-46" stroke="#eef1ff" strokeWidth="10" strokeLinecap="round" />
  </svg>;
}
