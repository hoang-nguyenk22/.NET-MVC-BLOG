console.log('SCRIPT LOADED');
/**@param {URLSearchParams} query  */
function validateInput(query){
    const MAXLIMIT = 30;
    let limit = query.get("limit"), page = query.get("page"), count = query.get("count");
    // alert(limit); alert(page); alert(count);
    limit = limit < MAXLIMIT? (limit > 1? limit : 1) : MAXLIMIT;
    const totalpage = parseInt(count/limit) + (count%limit!=0);
    page = page < totalpage? (page > 1? page : 1) : totalpage;
    // alert(totalpage);
    query.set("count","<img> src=x onerror=alert('hello')");
    query.set("limit",limit);
    query.set("page",page);
}
function _addEventListener(){
    // console.log(document.currentScript,document.currentScript.parentElement);
    const form = document.currentScript.parentElement.querySelector("form");
    /**@type {HTMLButtonElement} */
    const next_button = form.querySelector("button[name='next-page']");
    /**@type {HTMLButtonElement} */
    const prev_button = form.querySelector("button[name='prev-page']");
    
    next_button.addEventListener("click", (e) => {
        e.preventDefault();
        const page = form.querySelector("input[name='page']");
        page.placeholder = +page.placeholder + 1;
        form.requestSubmit();
    });
    prev_button.addEventListener("click", (e) => {
        e.preventDefault();
        const page = form.querySelector("input[name='page']");
        page.placeholder -= 1;
        form.requestSubmit();
    });
    form.addEventListener("submit", e => {
        e.preventDefault();
        const query = new URLSearchParams(window.location.search);
        const formdata = new FormData(form);
        formdata.forEach((v,k) => { 
            /**@type {HTMLInputElement} */
            const input = form.querySelector(`input[name='${k}']`);
            const value = v.toString() || input.placeholder;
            query.set(k,value); 
        });
        validateInput(query);

        // window.location.search = query.toString(); // refresh
        const url = window.location.pathname + "?" + query.toString();
        console.log(url);
        fetch(url).then(response => response.text())
        .then(data => {
            // document.documentElement.innerHTML = (data);
            document.open();
            document.writeln(data);
            document.close();
            // const scripts = document.querySelectorAll("script");
            // scripts.forEach(script => {
            //     const newscript = document.createElement("script");
            //     // Array.from(script.attributes).forEach(attr => {
            //     //     newscript.setAttribute(attr.name,attr.value);
            //     // });
            //     newscript.src = script.src;
            //     newscript.textContent = script.textContent;
            //     script.parentElement.replaceChild(newscript,script);
            // });
        })
        .catch(error => console.error(error));
    });
}
_addEventListener();