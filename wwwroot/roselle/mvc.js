// Chỉ hỗ trợ tương tác giao diện. Dữ liệu và nghiệp vụ được xử lý trong C#.
document.querySelectorAll('[data-toggle-password]').forEach(button=>button.addEventListener('click',()=>{const input=document.getElementById(button.dataset.togglePassword);input.type=input.type==='password'?'text':'password';button.textContent=input.type==='password'?'Hiện':'Ẩn'}));
document.querySelectorAll('img[data-fallback]').forEach(img=>img.addEventListener('error',()=>{if(!img.dataset.failed){img.dataset.failed='1';img.src='/roselle/assets/placeholder.svg'}}));
document.querySelectorAll('form[method="post"]').forEach(form=>form.addEventListener('submit',()=>{if(form.checkValidity())form.querySelectorAll('button[type="submit"],button:not([type])').forEach(button=>{button.disabled=true})}));
