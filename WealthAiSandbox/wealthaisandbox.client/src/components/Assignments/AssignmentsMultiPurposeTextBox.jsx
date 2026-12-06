import { useState, useEffect, useCallback, useRef } from 'react';
import { useDispatch, useSelector } from 'react-redux';
import { useNavigate } from 'react-router-dom';
import {
    FETCH_ASSIGNMENTS_INTENT_REQUEST,
    NAVIGATE_REQUEST,
    CLEAR_ASSIGNMENTS_INPUT_TEXT_REQUEST,
    SPEECH_RECOGNITION_NOT_SUPPORTED,
    SAMPLE_PROMPTS,
} from './constants';
import {
    selectAssignmentsTextBoxLoading,
    selectAssignmentsTextBoxTargetUrl,
    selectAssignmentsTextBoxInputText,
    selectAssignmentsTextBoxError,
} from './assignmentsMultiPurposeTextBoxSelector';
import './assignmentsMultiPurposeTextBox.scss';

const SpeechRecognition = window.SpeechRecognition || window.webkitSpeechRecognition;

const AssignmentsMultiPurposeTextBox = () => {
    const dispatch = useDispatch();
    const navigate = useNavigate();
    const recognitionRef = useRef(null);

    const isLoading = useSelector(selectAssignmentsTextBoxLoading);
    const targetUrl = useSelector(selectAssignmentsTextBoxTargetUrl);
    const userInput = useSelector(selectAssignmentsTextBoxInputText);
    const textBoxError = useSelector(selectAssignmentsTextBoxError);

    const [inputText, setInputText] = useState(userInput || '');
    const [listening, setListening] = useState(false);

    useEffect(() => {
        if (targetUrl?.trim()) {
            const path = targetUrl.startsWith('/') ? targetUrl : `/${targetUrl}`;
            dispatch({ type: NAVIGATE_REQUEST });
            navigate(path);
        }
    }, [targetUrl, dispatch, navigate]);

    const handleRouteUserIntent = useCallback((freeText) => {
        const textToSubmit = typeof freeText === 'string' ? freeText : inputText;
        if (!textToSubmit.trim()) return;

        dispatch({
            type: FETCH_ASSIGNMENTS_INTENT_REQUEST,
            payload: textToSubmit,
        });
    }, [dispatch, inputText]);

    const handleClearText = () => {
        setInputText('');
        dispatch({ type: CLEAR_ASSIGNMENTS_INPUT_TEXT_REQUEST });
    };

    const handlePromptClick = (prompt) => {
        setInputText(prompt);
        handleRouteUserIntent(prompt);
    };

    const handleVoiceSearch = useCallback(() => {
        if (isLoading || listening) return;

        if (!SpeechRecognition) {
            dispatch({ type: SPEECH_RECOGNITION_NOT_SUPPORTED });
            return;
        }

        const recognition = new SpeechRecognition();
        recognitionRef.current = recognition;
        recognition.lang = 'en-US';
        recognition.interimResults = true;

        let hasSubmitted = false;

        recognition.onstart = () => setListening(true);

        recognition.onresult = (event) => {
            if (hasSubmitted) return;

            let fullTranscript = '';
            let isFinalResult = false;

            for (let i = 0; i < event.results.length; i++) {
                fullTranscript += event.results[i][0].transcript;
                if (event.results[i].isFinal) {
                    isFinalResult = true;
                }
            }

            setInputText(fullTranscript);

            if (isFinalResult && fullTranscript.trim()) {
                hasSubmitted = true;
                handleRouteUserIntent(fullTranscript);
            }
        };

        recognition.onerror = (event) => {
            console.error('Speech recognition error:', event.error);
            setListening(false);
        };

        recognition.onend = () => {
            setListening(false);
            recognitionRef.current = null;
        };

        recognition.start();
    }, [isLoading, listening, handleRouteUserIntent, dispatch]);

    useEffect(() => {
        return () => {
            recognitionRef.current?.abort();
        };
    }, []);

    const handleTextBoxKeyDown = (e) => {
        if (e.key === 'Enter' && !e.shiftKey) {
            e.preventDefault();
            handleRouteUserIntent();
        }
    };

    useEffect(() => {
        const handleKeyDown = (e) => {
            if (e.key === 'Alt') return;

            // macOS Option+V produces '√'
            const isVKey = e.code === 'KeyV' || e.key.toLowerCase() === 'v' || e.key === '√';

            if (e.altKey && isVKey) {
                e.preventDefault();
                handleVoiceSearch();
            }
        };

        window.addEventListener('keydown', handleKeyDown);
        return () => window.removeEventListener('keydown', handleKeyDown);
    }, [handleVoiceSearch]);

    return (
        <div className="outer-textarea">
            <div className="textarea-wrapper">
                {isLoading && <div className="loading" role="status">Loading</div>}
                <button
                    className={`mic-img ${listening ? 'listening' : ''}`}
                    aria-label="Microphone"
                    onClick={handleVoiceSearch}
                    type="button"
                    disabled={isLoading}
                    title="Speak your filter or navigation request (Alt + V)"
                />
                <div className="input-container">
                    <textarea
                        value={inputText}
                        onChange={(e) => setInputText(e.target.value)}
                        onKeyDown={handleTextBoxKeyDown}
                        className="custom-textarea"
                        maxLength="1000"
                        aria-label="Filter assignments or ask where to navigate"
                        placeholder='Ask to filter or navigate (e.g., "Custodian Schwab with errored status" or "Where do I create 401K plans?")'
                    />
                    {inputText && (
                        <button
                            type="button"
                            className="clear-btn"
                            aria-label="Clear input"
                            onClick={handleClearText}
                        >
                            &times;
                        </button>
                    )}
                </div>
                <button
                    type="button"
                    className="go-btn"
                    onClick={() => handleRouteUserIntent()}
                    disabled={isLoading}
                >
                    GO
                </button>
            </div>
            {textBoxError && (
                <div className="div-error" role="alert">{textBoxError}</div>
            )}
            <div className="sample-prompts">
                <span>Try asking: </span>
                {SAMPLE_PROMPTS.map((prompt) => (
                   <button type="button"
                        key={prompt}
                        onClick={() => handlePromptClick(prompt)}
                        className="prompt-badge"
                    >
                        {prompt}
                   </button>
                ))}
            </div>
        </div>
    );
};

export default AssignmentsMultiPurposeTextBox;