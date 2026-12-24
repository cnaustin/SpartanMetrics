[&larr; Back to SpartanMetrics Documentation](../index.html)

# Send Feedback

Have a bug report, feature request, or question about **SpartanMetrics**? Fill out the form below to send an email to **cnaustin@yahoo.com**.

<div style="max-width:640px;padding:20px;border:1px solid #334155;border-radius:8px;background:#0f172a;margin-top:16px;">
  <label style="display:block;font-weight:600;margin-bottom:6px;">Feedback Category</label>
  <select id="fbCat" style="width:100%;padding:8px;margin-bottom:14px;border-radius:4px;background:#1e293b;color:#f8fafc;border:1px solid #475569;"><option>Feature Request</option><option>Bug Report</option><option>Documentation Feedback</option><option>General Question</option></select>
  <label style="display:block;font-weight:600;margin-bottom:6px;">Subject</label>
  <input id="fbSubj" type="text" style="width:100%;padding:8px;margin-bottom:14px;border-radius:4px;background:#1e293b;color:#f8fafc;border:1px solid #475569;" />
  <label style="display:block;font-weight:600;margin-bottom:6px;">Message</label>
  <textarea id="fbBody" rows="6" style="width:100%;padding:8px;margin-bottom:16px;border-radius:4px;background:#1e293b;color:#f8fafc;border:1px solid #475569;"></textarea>
  <div style="display:flex;flex-wrap:wrap;gap:10px;">
    <button type="button" onclick="sendFb('yahoo')" style="padding:10px 16px;background:#4f46e5;color:#fff;border:none;border-radius:6px;font-weight:600;cursor:pointer;">Send via Yahoo Mail</button>
    <button type="button" onclick="sendFb('gmail')" style="padding:10px 16px;background:#0284c7;color:#fff;border:none;border-radius:6px;font-weight:600;cursor:pointer;">Send via Gmail</button>
    <button type="button" onclick="sendFb('mailto')" style="padding:10px 16px;background:#1d4ed8;color:#fff;border:none;border-radius:6px;font-weight:600;cursor:pointer;">Default Mail App</button>
    <button type="button" onclick="sendFb('copy',this)" style="padding:10px 14px;background:#334155;color:#f8fafc;border:none;border-radius:6px;cursor:pointer;">Copy Message</button>
  </div>
</div>
<script>
function sendFb(mode,btn){const c=document.getElementById("fbCat").value;const r=document.getElementById("fbSubj").value.trim();const sub=r?"["+c+"] "+r:"[SpartanMetrics - "+c+"]";const body=document.getElementById("fbBody").value;const es=encodeURIComponent(sub);const eb=encodeURIComponent(body);if(mode==="yahoo")window.open("https://yahoo.com"+es+"&body="+eb,"_blank");else if(mode==="gmail")window.open("https://google.com"+es+"&body="+eb,"_blank");else if(mode==="mailto")window.location.href="mailto:cnaustin@https://yahoo.com"+es+"&body="+eb;else if(mode==="copy"){navigator.clipboard.writeText("To: cnaustin@yahoo.com\nSubject: "+sub+"\n\n"+body);btn.innerText="Copied Message!";}}
</script>