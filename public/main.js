export default {
  start: () => {
    const bind = () => {
      const cat = document.getElementById('fbCat');
      const subj = document.getElementById('fbSubj');
      const body = document.getElementById('fbBody');
      const yahoo = document.getElementById('btnYahoo');
      const gmail = document.getElementById('btnGmail');
      const mailto = document.getElementById('btnMailto');
      const copy = document.getElementById('btnCopy');
      if (!cat || !subj || !body || !yahoo || !gmail || !mailto || !copy) return;
      const to = ['cnaustin', 'yahoo.com'].join('@');
      const sync = () => {
        const s = subj.value.trim() ? `[${cat.value}] ${subj.value.trim()}` : `[SpartanMetrics - ${cat.value}]`;
        const b = body.value;
        const yUrl = new URL('https://' + ['compose','mail','yahoo','com'].join('.'));
        yUrl.searchParams.set('to', to);
        yUrl.searchParams.set('subj', s);
        yUrl.searchParams.set('body', b);
        yahoo.href = yUrl.toString();

        const gUrl = new URL('https://' + ['mail','google','com'].join('.'));
        gUrl.searchParams.set('view', 'cm');
        gUrl.searchParams.set('fs', '1');
        gUrl.searchParams.set('to', to);
        gUrl.searchParams.set('su', s);
        gUrl.searchParams.set('body', b);
        gmail.href = gUrl.toString();

        mailto.href = `mailto:${to}?subject=${encodeURIComponent(s)}&body=${encodeURIComponent(b)}`;
      };
      [cat, subj, body].forEach(el => { el.addEventListener('input', sync); el.addEventListener('change', sync); });
      sync();
      copy.addEventListener('click', async () => {
        const s = subj.value.trim() ? `[${cat.value}] ${subj.value.trim()}` : `[SpartanMetrics - ${cat.value}]`;
        const txt = `To: ${to}\nSubject: ${s}\n\n${body.value}`;
        try { await navigator.clipboard.writeText(txt); } catch { const t = document.createElement('textarea'); t.value = txt; document.body.appendChild(t); t.select(); document.execCommand('copy'); t.remove(); }
        copy.textContent = 'Copied Message!'; setTimeout(() => copy.textContent = 'Copy Message', 2000);
      });
    };
    if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', bind); else bind();
  }
};

