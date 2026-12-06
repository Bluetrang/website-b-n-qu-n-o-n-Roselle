const quantities=document.querySelectorAll('[data-price]');
function showTotal(){let total=0;quantities.forEach(input=>total+=Number(input.value||0)*Number(input.dataset.price));document.getElementById('invoice-total').textContent=total.toLocaleString('vi-VN')+' ₫'}
quantities.forEach(input=>input.addEventListener('input',showTotal));showTotal();
document.getElementById('product-search').addEventListener('input',e=>{const query=e.target.value.toLocaleLowerCase('vi');document.querySelectorAll('[data-product]').forEach(row=>row.hidden=!row.dataset.product.toLocaleLowerCase('vi').includes(query))});
