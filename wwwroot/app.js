function App() {
    const [page, setPage] = React.useState('home');
    const [message, setMessage] = React.useState('');
    const [welcome, setWelcome] = React.useState('');
    const [waiting, setWaiting] = React.useState(false);

    function goToPage(nextPage) {
        setMessage('');
        setPage(nextPage);
    }

    function handleForm(event) {
        event.preventDefault();
        if (waiting) return;

        const name = ($('#name').val() || '').trim();
        const email = ($('#email').val() || '').trim();
        const phone = ($('#phone').val() || '').trim();
        const address = ($('#address').val() || '').trim();
        const password = $('#password').val() || '';

        if (page === 'signup' && !name) return setMessage('Put your name in');
        if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email)) return setMessage('That email does not look right');
        if (page === 'signup' && !/^[+0-9() .-]{7,30}$/.test(phone)) return setMessage('Please check the phone number');
        if (page === 'signup' && !address) return setMessage('Please enter your address');
        if (!password || (page === 'signup' && password.length < 8)) {
            return setMessage(page === 'signup' ? 'Password needs at least 8 characters' : 'Please enter your password');
        }

        const formInfo = { email, password };
        if (page === 'signup') Object.assign(formInfo, { name, phone, address });

        setWaiting(true);
        setMessage('');
        $.ajax({
            url: '/api/account/' + page,
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify(formInfo),
            success: function (answer) {
                if (page === 'signup') {
                    setPage('signin');
                    setMessage(answer.message);
                } else {
                    setWelcome(answer.message);
                    setPage('welcome');
                }
            },
            error: function (reply) {
                const answer = reply.responseJSON;
                if (answer && answer.message) setMessage(answer.message);
                else if (answer && answer.errors) setMessage(Object.values(answer.errors).flat().join(' '));
                else setMessage('Try again');
            },
            complete: function () { setWaiting(false); }
        });
    }

    function signOut() {
        $.post('/api/account/signout')
            .done(function () { setWelcome(''); goToPage('home'); })
            .fail(function () { setMessage('Could not sign out'); });
    }

    if (page === 'home') {
        return <div>
            <h1>Home Page</h1>
            <p><a href="#signin" onClick={() => goToPage('signin')}>Sign In</a></p>
            <p><a href="#signup" onClick={() => goToPage('signup')}>Sign Up</a></p>
        </div>;
    }

    if (page === 'welcome') {
        return <div>
            <h1>{welcome}</h1>
            <p>Signed in</p>
            <button onClick={signOut}>Sign Out</button>
            <p role="status">{message}</p>
        </div>;
    }

    return <div>
        <h1>{page === 'signup' ? 'Sign Up' : 'Sign In'}</h1>
        <a href="#home" onClick={() => goToPage('home')}>Home</a>
        <p role="status">{message}</p>
        <form onSubmit={handleForm} noValidate>
            {page === 'signup' && <div><label htmlFor="name">Name:</label><br /><input id="name" maxLength="100" /></div>}
            <div><label htmlFor="email">Email:</label><br /><input id="email" type="email" maxLength="254" /></div>
            {page === 'signup' && <div><label htmlFor="phone">Phone:</label><br /><input id="phone" type="tel" maxLength="30" /></div>}
            {page === 'signup' && <div><label htmlFor="address">Address:</label><br /><input id="address" maxLength="200" /></div>}
            <div><label htmlFor="password">Password:</label><br /><input id="password" type="password" maxLength="128" /></div>
            <br />
            <button type="submit" disabled={waiting}>{page === 'signup' ? 'Create Profile' : 'Login'}</button>
        </form>
    </div>;
}

ReactDOM.createRoot(document.getElementById('root')).render(<App />);
